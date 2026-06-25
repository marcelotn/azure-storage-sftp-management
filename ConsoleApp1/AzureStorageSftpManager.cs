using Azure;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Storage;
using Azure.ResourceManager.Storage.Models;
using Azure.Storage.Blobs;

namespace ConsoleApp1;

/// <summary>
/// Manages Azure Storage SFTP operations including enabling SFTP, creating containers,
/// managing local users, and listing SFTP configurations.
/// </summary>
public class AzureStorageSftpManager
{
    private readonly ArmClient _armClient;
    private readonly TokenCredential _credential;
    private readonly string _subscriptionId;
    private readonly string _resourceGroupName;
    private readonly string _storageAccountName;

    /// <summary>
    /// Initializes a new instance of the AzureStorageSftpManager class.
    /// </summary>
    /// <param name="subscriptionId">Azure subscription ID</param>
    /// <param name="resourceGroupName">Resource group name containing the storage account</param>
    /// <param name="storageAccountName">Storage account name</param>
    /// <param name="credential">Azure credential for authentication</param>
    public AzureStorageSftpManager(
        string subscriptionId,
        string resourceGroupName,
        string storageAccountName,
        TokenCredential credential)
    {
        _subscriptionId = subscriptionId ?? throw new ArgumentNullException(nameof(subscriptionId));
        _resourceGroupName = resourceGroupName ?? throw new ArgumentNullException(nameof(resourceGroupName));
        _storageAccountName = storageAccountName ?? throw new ArgumentNullException(nameof(storageAccountName));

        // Store the credential for both ARM and data plane operations
        _credential = credential ?? throw new ArgumentNullException(nameof(credential));
        _armClient = new ArmClient(_credential);
    }

    /// <summary>
    /// Enables SFTP support on the storage account.
    /// 
    /// IMPORTANT: The storage account must have Hierarchical Namespace (HNS) enabled.
    /// This is a prerequisite for SFTP support.
    /// 
    /// Enabling SFTP incurs an hourly cost, so consider disabling it when not actively used.
    /// </summary>
    /// <returns>True if SFTP was successfully enabled, false otherwise</returns>
    public async Task<bool> EnableSftpAsync()
    {
        try
        {
            Console.WriteLine("🔄 Enabling SFTP support on the storage account...");

            // Get the storage account resource
            var storageAccount = await GetStorageAccountAsync();

            // Check if Hierarchical Namespace is enabled
            if (!storageAccount.Data.IsHnsEnabled.GetValueOrDefault())
            {
                Console.WriteLine("❌ ERROR: Hierarchical Namespace (HNS) must be enabled on the storage account.");
                Console.WriteLine("   You can enable HNS when creating the storage account or upgrade an existing account.");
                Console.WriteLine("   Learn more: https://learn.microsoft.com/azure/storage/blobs/upgrade-to-data-lake-storage-gen2-how-to");
                return false;
            }

            // Check if SFTP is already enabled
            if (storageAccount.Data.IsSftpEnabled.GetValueOrDefault())
            {
                Console.WriteLine("✅ SFTP is already enabled on this storage account.");
                return true;
            }

            // Enable SFTP - Update using CreateOrUpdateAsync from the collection
            var sku = storageAccount.Data.Sku;
            var kind = storageAccount.Data.Kind.GetValueOrDefault();
            var location = storageAccount.Data.Location;

            var updateParams = new StorageAccountCreateOrUpdateContent(sku, kind, location)
            {
                IsSftpEnabled = true,
                IsHnsEnabled = true
            };

            var accountCollection = (await GetResourceGroupAsync()).GetStorageAccounts();
            var updatedAccount = await accountCollection.CreateOrUpdateAsync(
                WaitUntil.Completed, 
                _storageAccountName, 
                updateParams);

            Console.WriteLine("✅ SFTP enabled successfully!");
            Console.WriteLine($"   Storage Account: {_storageAccountName}");
            Console.WriteLine($"   SFTP Endpoint: {_storageAccountName}.blob.core.windows.net");
            Console.WriteLine();
            Console.WriteLine("⚠️  Note: SFTP support incurs an hourly cost. Disable it when not in use.");

            return true;
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error enabling SFTP: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Creates a new container and a local SFTP user with full permissions on that container.
    /// Generates a secure password for the user.
    /// </summary>
    /// <param name="containerName">Name of the container to create (must be lowercase, 3-63 characters)</param>
    /// <param name="localUserName">Name of the local user to create (must be 3-64 characters)</param>
    /// <returns>A tuple containing the username and generated password, or null if creation failed</returns>
    public async Task<(string Username, string Password)?> CreateContainerAndLocalUserAsync(
        string containerName,
        string localUserName)
    {
        try
        {
            Console.WriteLine($"🔄 Creating container '{containerName}' and local user '{localUserName}'...");

            // Validate inputs
            if (!ValidateContainerName(containerName))
            {
                Console.WriteLine("❌ Invalid container name. Must be 3-63 characters, lowercase letters, numbers, and hyphens.");
                return null;
            }

            if (!ValidateLocalUserName(localUserName))
            {
                Console.WriteLine("❌ Invalid user name. Must be 3-64 characters.");
                return null;
            }

            // Step 1: Create the container
            var containerCreated = await CreateContainerAsync(containerName);
            if (!containerCreated)
            {
                return null;
            }

            // Step 2: Get the storage account
            var storageAccount = await GetStorageAccountAsync();

            // Step 3: Create the local user with permissions on the container
            Console.WriteLine($"🔄 Creating local user '{localUserName}'...");

            // Define permissions for the container
            // rwdlc = Read, Write, Delete, List, Create
            var permissionScope = new StoragePermissionScope(
                permissions: "rwdlc", // Full permissions
                service: "blob",
                resourceName: containerName);

            var localUserData = new StorageAccountLocalUserData
            {
                HasSshPassword = true, // Enable password authentication
                HomeDirectory = containerName // Set home directory to the container
            };
            localUserData.PermissionScopes.Add(permissionScope);

            // Create the local user
            var localUsers = storageAccount.GetStorageAccountLocalUsers();
            var localUserOperation = await localUsers.CreateOrUpdateAsync(
                WaitUntil.Completed,
                localUserName,
                localUserData);

            var localUser = localUserOperation.Value;

            Console.WriteLine($"✅ Local user '{localUserName}' created successfully!");

            // Step 4: Generate password for the local user
            Console.WriteLine("🔄 Generating secure password...");

            var passwordResponse = await localUser.RegeneratePasswordAsync();
            var password = passwordResponse.Value.SshPassword;

            if (string.IsNullOrEmpty(password))
            {
                Console.WriteLine("❌ Failed to generate password.");
                return null;
            }

            Console.WriteLine();
            Console.WriteLine("✅ Container and Local User created successfully!");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"📦 Container Name: {containerName}");
            Console.WriteLine($"👤 Username: {localUserName}");
            Console.WriteLine($"🔑 Password: {password}");
            Console.WriteLine($"🌐 SFTP Host: {_storageAccountName}.blob.core.windows.net");
            Console.WriteLine($"📁 Home Directory: /{containerName}");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine();
            Console.WriteLine("⚠️  IMPORTANT: Save this password securely!");
            Console.WriteLine("   You cannot retrieve it later. If lost, you must regenerate it.");
            Console.WriteLine();
            Console.WriteLine("📌 SFTP Connection Example:");
            Console.WriteLine($"   sftp {localUserName}.{_storageAccountName}@{_storageAccountName}.blob.core.windows.net");

            return (localUserName, password);
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error creating container and user: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Regenerates the password for an existing local user.
    /// The old password will be invalidated immediately after regeneration.
    /// </summary>
    /// <param name="localUserName">Name of the existing local user</param>
    /// <returns>The newly generated password, or null if regeneration failed</returns>
    public async Task<string?> RegenerateLocalUserPasswordAsync(string localUserName)
    {
        try
        {
            Console.WriteLine($"🔄 Regenerating password for local user '{localUserName}'...");

            // Validate input
            if (!ValidateLocalUserName(localUserName))
            {
                Console.WriteLine("❌ Invalid user name. Must be 3-64 characters.");
                return null;
            }

            // Get the storage account
            var storageAccount = await GetStorageAccountAsync();

            // Get the local user collection
            var localUsers = storageAccount.GetStorageAccountLocalUsers();

            // Check if user exists
            var existingUser = await localUsers.GetIfExistsAsync(localUserName);
            if (existingUser == null || !existingUser.HasValue)
            {
                Console.WriteLine($"❌ Local user '{localUserName}' does not exist.");
                Console.WriteLine("   Use option 3 to list all existing users.");
                return null;
            }

            var localUser = existingUser.Value;

            // Check if user has password authentication enabled
            if (!localUser.Data.HasSshPassword.GetValueOrDefault())
            {
                Console.WriteLine($"❌ Local user '{localUserName}' does not have password authentication enabled.");
                Console.WriteLine("   This user may only use SSH key authentication.");
                return null;
            }

            // Regenerate password
            Console.WriteLine("🔄 Generating new secure password...");
            var passwordResponse = await localUser.RegeneratePasswordAsync();
            var newPassword = passwordResponse.Value.SshPassword;

            if (string.IsNullOrEmpty(newPassword))
            {
                Console.WriteLine("❌ Failed to generate password.");
                return null;
            }

            Console.WriteLine();
            Console.WriteLine("✅ Password regenerated successfully!");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"👤 Username: {localUserName}");
            Console.WriteLine($"🔑 New Password: {newPassword}");
            Console.WriteLine($"🌐 SFTP Host: {_storageAccountName}.blob.core.windows.net");
            Console.WriteLine($"📁 Home Directory: {localUser.Data.HomeDirectory ?? "/"}");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine();
            Console.WriteLine("⚠️  IMPORTANT: The old password is now invalid!");
            Console.WriteLine("   Save this new password securely. You cannot retrieve it later.");
            Console.WriteLine();
            Console.WriteLine("📌 SFTP Connection Example:");
            Console.WriteLine($"   sftp {localUserName}.{_storageAccountName}@{_storageAccountName}.blob.core.windows.net");

            return newPassword;
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error regenerating password: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Lists all containers in the storage account and their associated local users.
    /// Shows permissions, home directories, and authentication methods for each user.
    /// </summary>
    public async Task ListContainersAndLocalUsersAsync()
    {
        try
        {
            Console.WriteLine("🔄 Retrieving containers and local users...");
            Console.WriteLine();

            // Get storage account
            var storageAccount = await GetStorageAccountAsync();

            // Step 1: List all blob containers
            Console.WriteLine("📦 CONTAINERS:");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            var containers = new List<string>();
            var blobServiceResource = storageAccount.GetBlobService();
            var blobContainers = blobServiceResource.GetBlobContainers();

            await foreach (var container in blobContainers)
            {
                var containerName = container.Data.Name;
                containers.Add(containerName);

                Console.WriteLine($"   📁 {containerName}");
                Console.WriteLine($"      Created: {container.Data.LastModifiedOn:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine($"      Public Access: {container.Data.PublicAccess?.ToString() ?? "None"}");
                Console.WriteLine();
            }

            if (containers.Count == 0)
            {
                Console.WriteLine("   (No containers found)");
                Console.WriteLine();
            }

            // Step 2: List all local users
            Console.WriteLine("👥 LOCAL USERS:");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            var localUsers = storageAccount.GetStorageAccountLocalUsers();
            var userCount = 0;

            await foreach (var user in localUsers)
            {
                userCount++;
                Console.WriteLine($"   👤 {user.Data.Name}");
                Console.WriteLine($"      Home Directory: {user.Data.HomeDirectory ?? "/"}");

                // Authentication methods
                var authMethods = new List<string>();
                if (user.Data.HasSshPassword.GetValueOrDefault())
                    authMethods.Add("Password");
                if (user.Data.HasSshKey.GetValueOrDefault())
                    authMethods.Add("SSH Key");

                Console.WriteLine($"      Authentication: {string.Join(", ", authMethods)}");

                // Permissions
                if (user.Data.PermissionScopes != null && user.Data.PermissionScopes.Count > 0)
                {
                    Console.WriteLine("      Permissions:");
                    foreach (var scope in user.Data.PermissionScopes)
                    {
                        var permissions = ParsePermissions(scope.Permissions);
                        Console.WriteLine($"         • Container: {scope.ResourceName}");
                        Console.WriteLine($"           Access: {permissions}");
                    }
                }
                else
                {
                    Console.WriteLine("      Permissions: None configured");
                }

                Console.WriteLine();
            }

            if (userCount == 0)
            {
                Console.WriteLine("   (No local users found)");
                Console.WriteLine();
            }

            // Step 3: Show container-to-user mapping
            Console.WriteLine("🔗 CONTAINER → USER MAPPING:");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

            if (containers.Count == 0 || userCount == 0)
            {
                Console.WriteLine("   (No mappings to show)");
                Console.WriteLine();
                return;
            }

            // Build a mapping of containers to users
            var containerUserMap = new Dictionary<string, List<string>>();

            await foreach (var user in localUsers)
            {
                if (user.Data.PermissionScopes != null)
                {
                    foreach (var scope in user.Data.PermissionScopes)
                    {
                        var containerName = scope.ResourceName;
                        if (!containerUserMap.ContainsKey(containerName))
                        {
                            containerUserMap[containerName] = new List<string>();
                        }
                        containerUserMap[containerName].Add(user.Data.Name);
                    }
                }
            }

            foreach (var container in containers)
            {
                Console.Write($"   📁 {container} → ");
                if (containerUserMap.TryGetValue(container, out var users))
                {
                    Console.WriteLine(string.Join(", ", users.Select(u => $"👤 {u}")));
                }
                else
                {
                    Console.WriteLine("(No users)");
                }
            }

            Console.WriteLine();
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error listing resources: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes a local user from the storage account.
    /// This will immediately revoke SFTP access for the user.
    /// </summary>
    /// <param name="localUserName">Name of the local user to delete</param>
    /// <returns>True if the user was successfully deleted, false otherwise</returns>
    public async Task<bool> DeleteLocalUserAsync(string localUserName)
    {
        try
        {
            Console.WriteLine($"🔄 Deleting local user '{localUserName}'...");

            // Validate input
            if (!ValidateLocalUserName(localUserName))
            {
                Console.WriteLine("❌ Invalid user name. Must be 3-64 characters.");
                return false;
            }

            // Get the storage account
            var storageAccount = await GetStorageAccountAsync();

            // Get the local user collection
            var localUsers = storageAccount.GetStorageAccountLocalUsers();

            // Check if user exists
            var existingUser = await localUsers.GetIfExistsAsync(localUserName);
            if (existingUser == null || !existingUser.HasValue)
            {
                Console.WriteLine($"❌ Local user '{localUserName}' does not exist.");
                Console.WriteLine("   Use option 3 to list all existing users.");
                return false;
            }

            var localUser = existingUser.Value;

            // Get user details before deletion for display
            var homeDirectory = localUser.Data.HomeDirectory ?? "(none)";
            var permissionCount = localUser.Data.PermissionScopes?.Count ?? 0;

            // Delete the user
            await localUser.DeleteAsync(WaitUntil.Completed);

            Console.WriteLine();
            Console.WriteLine("✅ Local user deleted successfully!");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"👤 Deleted User: {localUserName}");
            Console.WriteLine($"📁 Home Directory: {homeDirectory}");
            Console.WriteLine($"🔒 Permissions Removed: {permissionCount} scope(s)");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine();
            Console.WriteLine("⚠️  IMPORTANT: The user can no longer access SFTP.");
            Console.WriteLine("   All SFTP connections with this username will be rejected.");

            return true;
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error deleting user: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Deletes a blob container from the storage account.
    /// WARNING: This will delete ALL blobs and data in the container!
    /// </summary>
    /// <param name="containerName">Name of the container to delete</param>
    /// <returns>True if the container was successfully deleted, false otherwise</returns>
    public async Task<bool> DeleteContainerAsync(string containerName)
    {
        try
        {
            Console.WriteLine($"🔄 Deleting container '{containerName}'...");

            // Validate input
            if (!ValidateContainerName(containerName))
            {
                Console.WriteLine("❌ Invalid container name. Must be 3-63 characters, lowercase letters, numbers, and hyphens.");
                return false;
            }

            // Create BlobServiceClient for data plane operations
            var blobServiceUri = new Uri($"https://{_storageAccountName}.blob.core.windows.net");
            var blobServiceClient = new BlobServiceClient(blobServiceUri, _credential);

            // Get container client
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Check if container exists
            if (!await containerClient.ExistsAsync())
            {
                Console.WriteLine($"❌ Container '{containerName}' does not exist.");
                Console.WriteLine("   Use option 3 to list all existing containers.");
                return false;
            }

            // Get container properties before deletion for display
            var properties = await containerClient.GetPropertiesAsync();
            var hasBlobs = false;

            // Check if container has blobs (limit to 1 for quick check)
            await foreach (var blob in containerClient.GetBlobsAsync().Take(1))
            {
                hasBlobs = true;
                break;
            }

            // Delete the container
            await containerClient.DeleteAsync();

            Console.WriteLine();
            Console.WriteLine("✅ Container deleted successfully!");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"📦 Deleted Container: {containerName}");
            Console.WriteLine($"📊 Had Data: {(hasBlobs ? "Yes (all blobs deleted)" : "No (empty)")}");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine();
            Console.WriteLine("⚠️  IMPORTANT: The container and ALL its contents have been permanently deleted.");
            Console.WriteLine("   Any users with permissions to this container can no longer access it.");
            Console.WriteLine();
            Console.WriteLine("💡 Tip: Remember to delete or update local users that had permissions to this container.");

            return true;
        }
        catch (RequestFailedException ex)
        {
            Console.WriteLine($"❌ Azure Request Failed: {ex.Message}");
            Console.WriteLine($"   Error Code: {ex.ErrorCode}");

            if (ex.ErrorCode == "ContainerBeingDeleted")
            {
                Console.WriteLine("   The container is already being deleted. Please wait a moment and try again.");
            }
            else if (ex.ErrorCode == "LeaseIdMissing")
            {
                Console.WriteLine("   The container has an active lease. Break the lease first before deleting.");
            }

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error deleting container: {ex.Message}");
            return false;
        }
    }

    #region Helper Methods

    /// <summary>
    /// Gets the resource group resource from Azure.
    /// </summary>
    private async Task<ResourceGroupResource> GetResourceGroupAsync()
    {
        var subscriptionResource = _armClient.GetSubscriptionResource(
            new ResourceIdentifier($"/subscriptions/{_subscriptionId}"));

        var resourceGroupResource = await subscriptionResource.GetResourceGroupAsync(_resourceGroupName);
        return resourceGroupResource.Value;
    }

    /// <summary>
    /// Gets the storage account resource from Azure.
    /// </summary>
    private async Task<StorageAccountResource> GetStorageAccountAsync()
    {
        var resourceGroup = await GetResourceGroupAsync();
        var storageAccounts = resourceGroup.GetStorageAccounts();

        var storageAccount = await storageAccounts.GetAsync(_storageAccountName);
        return storageAccount.Value;
    }

    /// <summary>
    /// Creates a blob container in the storage account.
    /// </summary>
    private async Task<bool> CreateContainerAsync(string containerName)
    {
        try
        {
            Console.WriteLine($"🔄 Creating container '{containerName}'...");

            // Create BlobServiceClient for data plane operations
            var blobServiceUri = new Uri($"https://{_storageAccountName}.blob.core.windows.net");
            var blobServiceClient = new BlobServiceClient(blobServiceUri, _credential);

            // Check if container already exists
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            if (await containerClient.ExistsAsync())
            {
                Console.WriteLine($"✅ Container '{containerName}' already exists.");
                return true;
            }

            // Create new container
            await blobServiceClient.CreateBlobContainerAsync(containerName);

            Console.WriteLine($"✅ Container '{containerName}' created successfully!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error creating container: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Validates a container name according to Azure naming rules.
    /// Container names must be 3-63 characters, lowercase letters, numbers, and hyphens only.
    /// </summary>
    private bool ValidateContainerName(string containerName)
    {
        if (string.IsNullOrWhiteSpace(containerName))
            return false;

        if (containerName.Length < 3 || containerName.Length > 63)
            return false;

        // Must start with letter or number
        if (!char.IsLetterOrDigit(containerName[0]))
            return false;

        // Must be lowercase letters, numbers, and hyphens
        return containerName.All(c => char.IsLower(c) || char.IsDigit(c) || c == '-');
    }

    /// <summary>
    /// Validates a local user name.
    /// User names must be 3-64 characters.
    /// </summary>
    private bool ValidateLocalUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        return userName.Length >= 3 && userName.Length <= 64;
    }

    /// <summary>
    /// Parses permission string into human-readable format.
    /// r = Read, w = Write, d = Delete, l = List, c = Create
    /// </summary>
    private string ParsePermissions(string permissions)
    {
        if (string.IsNullOrEmpty(permissions))
            return "None";

        var permList = new List<string>();

        if (permissions.Contains('r')) permList.Add("Read");
        if (permissions.Contains('w')) permList.Add("Write");
        if (permissions.Contains('d')) permList.Add("Delete");
        if (permissions.Contains('l')) permList.Add("List");
        if (permissions.Contains('c')) permList.Add("Create");

        return string.Join(", ", permList);
    }

    #endregion
}
