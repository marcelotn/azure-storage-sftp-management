extern alias AzureIdentity;

using Azure;
using Azure.Core;
using Azure.ResourceManager;
using ConsoleApp1;
using DefaultAzureCredential = AzureIdentity::Azure.Identity.DefaultAzureCredential;

// Azure Storage SFTP Management Console Application
// This application demonstrates how to manage SFTP access to Azure Blob Storage

Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║         Azure Storage SFTP Management Tool                   ║");
Console.WriteLine("║         Educational Console Application                      ║");
Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// Configuration - Replace with your Azure details
Console.WriteLine("📋 Configuration:");
Console.WriteLine("   Please provide your Azure Storage Account details:");
Console.WriteLine();

Console.Write("   Subscription ID: ");
var subscriptionId = Console.ReadLine()?.Trim();

Console.Write("   Resource Group Name: ");
var resourceGroup = Console.ReadLine()?.Trim();

Console.Write("   Storage Account Name: ");
var storageAccount = Console.ReadLine()?.Trim();

// Validate inputs
if (string.IsNullOrWhiteSpace(subscriptionId) ||
    string.IsNullOrWhiteSpace(resourceGroup) ||
    string.IsNullOrWhiteSpace(storageAccount))
{
    Console.WriteLine();
    Console.WriteLine("❌ All fields are required. Exiting...");
    return;
}

// Optional: Get tenant ID to avoid multi-tenant issues
Console.WriteLine();
Console.Write("   Tenant ID (optional, press Enter to skip): ");
var tenantId = Console.ReadLine()?.Trim();

Console.WriteLine();
Console.WriteLine("🔐 Authentication:");
Console.WriteLine("   Using DefaultAzureCredential for authentication.");
Console.WriteLine("   Trying: Environment → Managed Identity → Visual Studio → Azure CLI → PowerShell");
Console.WriteLine();

try
{
    // Create credential using extern alias to avoid type ambiguity
    Console.WriteLine("🔐 Initializing authentication...");
    TokenCredential credential;

    try
    {
        // If tenant ID is provided, use it to avoid multi-tenant issues
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            Console.WriteLine($"   Using specific tenant: {tenantId}");
            var options = new AzureIdentity::Azure.Identity.DefaultAzureCredentialOptions
            {
                TenantId = tenantId
            };
            credential = new AzureIdentity::Azure.Identity.DefaultAzureCredential(options);
        }
        else
        {
            credential = new DefaultAzureCredential();
        }
        Console.WriteLine("✅ Credential created successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Failed to create credential: {ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 Troubleshooting Steps:");
        Console.WriteLine("   1. Run: az login");
        Console.WriteLine("   2. Or sign in via Visual Studio (Tools → Options → Azure Service Authentication)");
        Console.WriteLine("   3. Verify Azure CLI is installed: az --version");
        Console.WriteLine();
        Console.WriteLine($"Technical details: {ex.GetType().Name}");
        return;
    }

    // Test authentication before proceeding
    Console.WriteLine("🔐 Testing Azure authentication...");
    try
    {
        // Try to create ArmClient to validate credentials
        var testClient = new ArmClient(credential);
        var subscriptionResource = testClient.GetSubscriptionResource(
            new ResourceIdentifier($"/subscriptions/{subscriptionId}"));

        // Test if we can access the subscription
        var subResponse = await subscriptionResource.GetAsync();
        Console.WriteLine($"✅ Successfully authenticated to subscription: {subResponse.Value.Data.DisplayName}");
    }
    catch (RequestFailedException ex) when (ex.Status == 401 || ex.Status == 403)
    {
        Console.WriteLine($"❌ Authentication failed: {ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 Common Issues:");
        Console.WriteLine("   • Not logged in to Azure - Run: az login");
        Console.WriteLine("   • Wrong subscription ID - Verify with: az account list");
        Console.WriteLine("   • Insufficient permissions - Contact your Azure administrator");
        return;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Failed to connect to Azure: {ex.Message}");
        Console.WriteLine();
        Console.WriteLine("💡 Possible Issues:");
        Console.WriteLine("   • Invalid subscription ID");
        Console.WriteLine("   • Network connectivity issues");
        Console.WriteLine("   • Azure service outage");
        return;
    }

    Console.WriteLine();

    // Initialize the SFTP manager
    var manager = new AzureStorageSftpManager(subscriptionId, resourceGroup, storageAccount, credential);

    // Main menu loop
    bool exit = false;
    while (!exit)
    {
        ShowMenu();
        var choice = Console.ReadLine()?.Trim();

        Console.WriteLine();

        switch (choice)
        {
            case "1":
                await manager.EnableSftpAsync();
                break;

            case "2":
                await CreateContainerAndUser(manager);
                break;

            case "3":
                await manager.ListContainersAndLocalUsersAsync();
                break;

            case "4":
                await RegeneratePassword(manager);
                break;

            case "5":
                await DeleteLocalUser(manager);
                break;

            case "6":
                await DeleteContainer(manager);
                break;

            case "7":
                exit = true;
                Console.WriteLine("👋 Goodbye!");
                break;

            default:
                Console.WriteLine("❌ Invalid choice. Please select 1-7.");
                break;
        }

        if (!exit)
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Fatal Error: {ex.Message}");
    Console.WriteLine($"   Type: {ex.GetType().Name}");
    Console.WriteLine();
    Console.WriteLine("💡 Common Issues:");
    Console.WriteLine("   • Ensure you're authenticated with Azure (run 'az login' or use Visual Studio)");
    Console.WriteLine("   • Verify you have permissions on the subscription and storage account");
    Console.WriteLine("   • Check that the storage account exists and has Hierarchical Namespace enabled");
}

static void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║                        MAIN MENU                              ║");
    Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
    Console.WriteLine("║  1. Enable SFTP on Storage Account                           ║");
    Console.WriteLine("║  2. Create Container and Local User                          ║");
    Console.WriteLine("║  3. List All Containers and Local Users                      ║");
    Console.WriteLine("║  4. Regenerate Password for Existing User                    ║");
    Console.WriteLine("║  5. Delete Local User                                        ║");
    Console.WriteLine("║  6. Delete Container                                         ║");
    Console.WriteLine("║  7. Exit                                                     ║");
    Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
    Console.WriteLine();
    Console.Write("   Select an option (1-7): ");
}

static async Task CreateContainerAndUser(AzureStorageSftpManager manager)
{
    Console.WriteLine("📦 Create Container and Local User");
    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    Console.WriteLine();

    Console.Write("   Container name (3-63 chars, lowercase): ");
    var containerName = Console.ReadLine()?.Trim().ToLower();

    Console.Write("   Local user name (3-64 chars): ");
    var userName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(containerName) || string.IsNullOrWhiteSpace(userName))
    {
        Console.WriteLine("❌ Container name and user name are required.");
        return;
    }

    Console.WriteLine();
    await manager.CreateContainerAndLocalUserAsync(containerName, userName);
}

static async Task RegeneratePassword(AzureStorageSftpManager manager)
{
    Console.WriteLine("🔄 Regenerate Password for Existing User");
    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    Console.WriteLine();
    Console.WriteLine("💡 Tip: Use option 3 to list all existing users first.");
    Console.WriteLine();

    Console.Write("   Local user name: ");
    var userName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(userName))
    {
        Console.WriteLine("❌ User name is required.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("⚠️  Warning: The old password will be invalidated immediately.");
    Console.Write("   Continue? (y/N): ");
    var confirm = Console.ReadLine()?.Trim().ToLower();

    if (confirm != "y" && confirm != "yes")
    {
        Console.WriteLine("❌ Operation cancelled.");
        return;
    }

    Console.WriteLine();
    await manager.RegenerateLocalUserPasswordAsync(userName);
}

static async Task DeleteLocalUser(AzureStorageSftpManager manager)
{
    Console.WriteLine("🗑️  Delete Local User");
    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    Console.WriteLine();
    Console.WriteLine("💡 Tip: Use option 3 to list all existing users first.");
    Console.WriteLine();

    Console.Write("   Local user name to delete: ");
    var userName = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(userName))
    {
        Console.WriteLine("❌ User name is required.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("⚠️  WARNING: This will permanently delete the user and revoke all SFTP access!");
    Console.WriteLine("   The user will no longer be able to connect via SFTP.");
    Console.Write("   Are you sure you want to delete this user? (y/N): ");
    var confirm = Console.ReadLine()?.Trim().ToLower();

    if (confirm != "y" && confirm != "yes")
    {
        Console.WriteLine("❌ Operation cancelled.");
        return;
    }

    Console.WriteLine();
    await manager.DeleteLocalUserAsync(userName);
}

static async Task DeleteContainer(AzureStorageSftpManager manager)
{
    Console.WriteLine("🗑️  Delete Container");
    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
    Console.WriteLine();
    Console.WriteLine("💡 Tip: Use option 3 to list all existing containers first.");
    Console.WriteLine();

    Console.Write("   Container name to delete: ");
    var containerName = Console.ReadLine()?.Trim().ToLower();

    if (string.IsNullOrWhiteSpace(containerName))
    {
        Console.WriteLine("❌ Container name is required.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("⚠️  DANGER: This will PERMANENTLY DELETE the container and ALL its data!");
    Console.WriteLine("   • All blobs in the container will be deleted");
    Console.WriteLine("   • This action CANNOT be undone");
    Console.WriteLine("   • Any backups or snapshots must be managed separately");
    Console.WriteLine();
    Console.Write($"   Type the container name '{containerName}' to confirm: ");
    var confirmation = Console.ReadLine()?.Trim().ToLower();

    if (confirmation != containerName)
    {
        Console.WriteLine("❌ Container name does not match. Operation cancelled.");
        return;
    }

    Console.WriteLine();
    await manager.DeleteContainerAsync(containerName);
}
