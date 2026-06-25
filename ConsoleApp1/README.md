# Azure Storage SFTP Management Tool

## 📚 Overview

This educational console application demonstrates how to manage **SSH File Transfer Protocol (SFTP)** access to **Azure Blob Storage**. It's designed to help you learn about Azure Storage SFTP capabilities through practical, hands-on examples.

## 🎯 Learning Objectives

After using this application, you'll understand:

1. **SFTP Support in Azure Storage** - How to enable and manage SFTP on Azure Blob Storage
2. **Local User Authentication** - How Azure manages SFTP users independently from Azure AD
3. **Container Permissions** - How to grant granular access to storage containers
4. **Azure SDK Usage** - How to interact with Azure Resource Manager and Storage APIs

---

## 🚀 Features

### 1. Enable SFTP on Storage Account
- Validates prerequisites (Hierarchical Namespace)
- Enables SFTP support via Azure Resource Manager
- Provides detailed feedback and error messages

### 2. Create Container and Local User
- Creates a new blob container
- Creates an SFTP local user with full permissions
- Generates a secure password automatically
- Returns connection details for SFTP clients

### 3. List All Containers and Local Users
- Displays all containers in the storage account
- Shows all local users and their permissions
- Maps which users have access to which containers

### 4. Regenerate Password for Existing User
- Regenerates password for an existing local user
- Validates user exists before regeneration
- Requires confirmation before invalidating old password
- Returns new password with connection details

### 5. Delete Local User ✨ NEW
- Permanently removes a local SFTP user
- Immediately revokes all SFTP access
- Requires explicit confirmation
- Shows detailed information about deleted user

### 6. Delete Container ✨ NEW
- Permanently deletes a blob container and all its data
- Requires typing container name to confirm
- Multiple safety warnings before deletion
- Reports whether container had data

---

## 📋 Prerequisites

### Azure Resources

1. **Azure Subscription** - An active Azure subscription
2. **Storage Account** with:
   - **Standard general-purpose v2** or **Premium block blob** account type
   - **Hierarchical Namespace (HNS) enabled** - Required for SFTP support
   - Located in a supported region

### Development Environment

- **.NET 10.0 SDK** or later
- **Azure CLI** (optional, for authentication)
- **Visual Studio 2026** or **VS Code** with C# support

### Azure Permissions

Your Azure account needs:
- **Contributor** or **Storage Account Contributor** role on the storage account
- Permission to create local users and containers

---

## 🔧 Setup Instructions

### Step 1: Create Azure Storage Account with HNS

If you don't have a storage account with Hierarchical Namespace enabled:

#### Using Azure Portal:
1. Navigate to [Azure Portal](https://portal.azure.com)
2. Click **Create a resource** → **Storage account**
3. Fill in basic details:
   - **Subscription**: Your subscription
   - **Resource group**: Create new or use existing
   - **Storage account name**: Must be globally unique (3-24 lowercase letters/numbers)
   - **Region**: Choose your preferred region
   - **Performance**: Standard
   - **Redundancy**: LRS (for learning) or your preferred option
4. Go to **Advanced** tab
5. Under **Data Lake Storage Gen2**, enable **Hierarchical namespace** ✅
6. Click **Review + Create** → **Create**

#### Using Azure CLI:
```bash
# Set variables
RESOURCE_GROUP="my-learning-rg"
STORAGE_ACCOUNT="mystoragesftp001"  # Must be globally unique
LOCATION="eastus"

# Create resource group
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create storage account with HNS enabled
az storage account create \
  --name $STORAGE_ACCOUNT \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true
```

### Step 2: Authenticate with Azure

Choose one method:

#### Option A: Azure CLI (Recommended for learning)
```bash
az login
```

#### Option B: Visual Studio
- Open Visual Studio
- Go to **Tools** → **Options** → **Azure Service Authentication**
- Sign in with your Azure account

#### Option C: Environment Variables
```bash
# Set these environment variables
$env:AZURE_TENANT_ID = "your-tenant-id"
$env:AZURE_CLIENT_ID = "your-client-id"
$env:AZURE_CLIENT_SECRET = "your-client-secret"
```

### Step 3: Build and Run

```bash
# Clone or navigate to the project directory
cd ConsoleApp1

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

---

## 📖 Usage Guide

### Running the Application

1. **Start the application**
   ```bash
   dotnet run
   ```

2. **Provide Azure details** when prompted:
   - **Subscription ID**: Find in Azure Portal → Subscriptions
   - **Resource Group Name**: The resource group containing your storage account
   - **Storage Account Name**: Your storage account name
   - **Tenant ID** (optional): Your Azure AD tenant ID (helps avoid multi-tenant auth issues)

3. **Choose an option** from the menu (1-7)

### Menu Options Explained

#### Option 1: Enable SFTP on Storage Account

**What it does:**
- Checks if Hierarchical Namespace is enabled
- Enables SFTP support on the storage account
- Shows the SFTP endpoint URL

**When to use:**
- First time setting up SFTP on your storage account
- After disabling SFTP and wanting to re-enable it

**Important Notes:**
- ⚠️ SFTP support incurs an **hourly cost** (~$0.06/hour or ~$44/month)
- Disable SFTP when not actively using it to save costs
- HNS cannot be disabled once enabled

**Expected Output:**
```
✅ SFTP enabled successfully!
   Storage Account: mystoragesftp001
   SFTP Endpoint: mystoragesftp001.blob.core.windows.net

⚠️  Note: SFTP support incurs an hourly cost. Disable it when not in use.
```

---

#### Option 2: Create Container and Local User

**What it does:**
1. Creates a new blob container
2. Creates an SFTP local user
3. Grants the user full permissions (Read, Write, Delete, List, Create) on the container
4. Generates a secure password (32+ characters)
5. Sets the container as the user's home directory

**Inputs:**
- **Container name**: 3-63 characters, lowercase letters, numbers, hyphens (e.g., `my-data-container`)
- **User name**: 3-64 characters (e.g., `sftpuser01`)

**Expected Output:**
```
✅ Container and Local User created successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
📦 Container Name: my-data-container
👤 Username: sftpuser01
🔑 Password: Abc123XyZ...32CharPassword...
🌐 SFTP Host: mystoragesftp001.blob.core.windows.net
📁 Home Directory: /my-data-container
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: Save this password securely!
   You cannot retrieve it later. If lost, you must regenerate it.

📌 SFTP Connection Example:
   sftp sftpuser01.mystoragesftp001@mystoragesftp001.blob.core.windows.net
```

**⚠️ Important:**
- **Save the password immediately!** Azure generates it and never stores it
- You cannot retrieve the password later
- If lost, you must regenerate a new password

---

#### Option 3: List All Containers and Local Users

**What it does:**
- Lists all blob containers with creation dates
- Lists all local users with their authentication methods and permissions
- Shows a mapping of which users can access which containers

**Expected Output:**
```
📦 CONTAINERS:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
   📁 my-data-container
	  Created: 2025-01-15 10:30:45
	  Public Access: None

   📁 backup-files
	  Created: 2025-01-15 11:00:12
	  Public Access: None

👥 LOCAL USERS:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
   👤 sftpuser01
	  Home Directory: /my-data-container
	  Authentication: Password
	  Permissions:
		 • Container: my-data-container
		   Access: Read, Write, Delete, List, Create

   👤 sftpuser02
	  Home Directory: /backup-files
	  Authentication: Password, SSH Key
	  Permissions:
		 • Container: backup-files
		   Access: Read, List

🔗 CONTAINER → USER MAPPING:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
   📁 my-data-container → 👤 sftpuser01
   📁 backup-files → 👤 sftpuser02
```

---

#### Option 4: Regenerate Password for Existing User

**What it does:**
1. Validates that the user exists
2. Checks if password authentication is enabled for the user
3. Requests confirmation before proceeding
4. Regenerates a new secure password (32+ characters)
5. Invalidates the old password immediately
6. Returns the new password with connection details

**Inputs:**
- **User name**: Existing local user name (3-64 characters)
- **Confirmation**: y/yes to confirm operation

**Expected Output:**
```
✅ Password regenerated successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
👤 Username: sftpuser01
🔑 New Password: Xyz789NewPassword...32CharPassword...
🌐 SFTP Host: mystoragesftp001.blob.core.windows.net
📁 Home Directory: /my-data-container
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The old password is now invalid!
   Save this new password securely. You cannot retrieve it later.

📌 SFTP Connection Example:
   sftp sftpuser01.mystoragesftp001@mystoragesftp001.blob.core.windows.net
```

**When to use:**
- Lost or forgotten password
- Security breach or suspected compromise
- Regular password rotation policy
- Password sharing needs to be revoked

**⚠️ Important:**
- The **old password is invalidated immediately** and cannot be used
- Active SFTP connections using the old password may be disconnected
- You must provide the new password to any applications/users
- Use option 3 first to see list of existing users

---

#### Option 5: Delete Local User ✨ NEW

**What it does:**
1. Validates that the user exists
2. Requests explicit confirmation (y/yes)
3. Permanently deletes the local user from the storage account
4. Revokes all SFTP access immediately
5. Removes all permission scopes for the user

**Inputs:**
- **User name**: Existing local user name to delete
- **Confirmation**: y/yes to confirm deletion

**Expected Output:**
```
✅ Local user deleted successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
👤 Deleted User: sftpuser01
📁 Home Directory: my-data-container
🔒 Permissions Removed: 1 scope(s)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The user can no longer access SFTP.
   All SFTP connections with this username will be rejected.
```

**When to use:**
- Revoking SFTP access for a user
- Cleaning up unused user accounts
- Security incident requiring immediate access revocation
- User no longer needs access to the storage account

**⚠️ WARNINGS:**
- **Immediately revokes SFTP access** - The user cannot connect anymore
- **Cannot be undone** - The user must be recreated if access is needed again
- **All permissions are lost** - All container access permissions are permanently removed
- Active SFTP sessions using this user will be terminated

**💡 Tip:** Use option 3 first to see list of existing users before deleting.

---

#### Option 6: Delete Container ✨ NEW

**What it does:**
1. Validates that the container exists
2. Requires typing the exact container name to confirm
3. **PERMANENTLY deletes the container and ALL blobs inside**
4. Cannot be undone (data is permanently lost)

**Inputs:**
- **Container name**: Container name to delete (lowercase)
- **Confirmation**: Must type the exact container name to proceed

**Expected Output:**
```
✅ Container deleted successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
📦 Deleted Container: my-data-container
📊 Had Data: Yes (all blobs deleted)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The container and ALL its contents have been permanently deleted.
   Any users with permissions to this container can no longer access it.

💡 Tip: Remember to delete or update local users that had permissions to this container.
```

**When to use:**
- Removing test/development containers
- Cleaning up unused storage
- Decommissioning projects
- Freeing up storage space

**⚠️ CRITICAL WARNINGS:**
- **PERMANENTLY DELETES ALL DATA** - All blobs in the container are deleted
- **CANNOT BE UNDONE** - No recovery without backups
- **Breaks user access** - Users with permissions to this container lose access
- **No recycle bin** - Unless soft delete is configured separately

**💡 Best Practices:**
1. **BACKUP DATA FIRST** - Download all important files before deleting
2. Use option 3 to list containers before deleting
3. Delete associated users first (option 5)
4. Verify no production data exists in the container
5. Document what was deleted and when

**💡 Tip:** Use option 3 first to see list of existing containers before deleting.

---

## 🔌 Testing SFTP Connection

After creating a user, you can test the SFTP connection using various SFTP clients.

### Using WinSCP (Windows)

1. **Download and install** [WinSCP](https://winscp.net/)
2. **Open WinSCP** and create a new session:
   - **File protocol**: SFTP
   - **Host name**: `mystoragesftp001.blob.core.windows.net`
   - **Port**: 22
   - **User name**: `sftpuser01.mystoragesftp001` (format: `username.storageaccount`)
   - **Password**: The generated password
3. Click **Login**

### Using Command Line (Linux/Mac/Windows PowerShell)

```bash
# Basic connection
sftp sftpuser01.mystoragesftp001@mystoragesftp001.blob.core.windows.net

# Upload a file
sftp> put localfile.txt remotefile.txt

# List files
sftp> ls

# Download a file
sftp> get remotefile.txt localfile.txt

# Exit
sftp> bye
```

### Using FileZilla

1. **Download and install** [FileZilla](https://filezilla-project.org/)
2. **Open FileZilla** and enter at the top:
   - **Host**: `sftp://mystoragesftp001.blob.core.windows.net`
   - **Username**: `sftpuser01.mystoragesftp001`
   - **Password**: The generated password
   - **Port**: 22
3. Click **Quickconnect**

---

## 🧠 Key Concepts Explained

### 1. Hierarchical Namespace (HNS)

**What is it?**
- A feature that organizes blobs in a directory-like structure
- Required for SFTP support
- Also known as Azure Data Lake Storage Gen2

**Why is it needed?**
- SFTP clients expect a file system hierarchy (folders/directories)
- Standard blob storage uses a flat namespace (no real folders)
- HNS provides true directory semantics

**Important:**
- ⚠️ Once enabled, HNS **cannot be disabled**
- Some blob features may behave differently with HNS

### 2. Local Users

**What are they?**
- SFTP-specific user identities managed within the storage account
- **Independent from Azure Active Directory (AAD)** users
- Used exclusively for SFTP authentication

**Key Characteristics:**
- Maximum 50,000 local users per storage account
- Each user can have container-level permissions
- Support password and/or SSH key authentication
- Cannot be used for REST API or Azure Portal access

**Local Users vs. Azure AD:**
| Feature | Local Users | Azure AD |
|---------|-------------|----------|
| Authentication | SFTP only | REST, Portal, CLI, SDK |
| Identity Source | Storage account | Azure Active Directory |
| RBAC Support | ❌ No | ✅ Yes |
| ACL Support | ✅ Yes | ✅ Yes |
| Use Case | SFTP transfers | All Azure services |

### 3. Permission Model

**Container Permissions:**
- **r** (Read): Read blob content
- **w** (Write): Modify blob content
- **d** (Delete): Delete blobs
- **l** (List): List blobs in container
- **c** (Create): Create new blobs

**Permission Scope:**
```csharp
var permissionScope = new StoragePermissionScope
{
	Permissions = "rwdlc", // Full access
	Service = "blob",
	ResourceName = "my-container"
};
```

**Important:**
- Permissions are container-specific
- One user can have different permissions on different containers
- Permissions do not apply to REST API or Azure Portal access

### 4. Authentication Methods

#### Password Authentication
- **Azure-generated**: Minimum 32 characters, cryptographically secure
- **Not retrievable**: Save immediately after creation
- **Regeneration**: Create a new password anytime (invalidates old one)

#### SSH Key Pair Authentication
- **Public key**: Stored in Azure (up to 10 per user)
- **Private key**: Kept secret by the user
- **More secure**: Recommended for production environments
- **No password**: More convenient for automation

### 5. Home Directory

**What is it?**
- The default directory an SFTP client lands in after connecting
- Usually set to a specific container

**Example:**
```
Home Directory: /my-data-container

# When user connects via SFTP, they start in:
/my-data-container/
```

---

## 🔐 Security Best Practices

### 1. Password Management
- ✅ **Save passwords securely** in a password manager
- ✅ **Rotate passwords regularly** (regenerate every 90 days)
- ✅ **Use unique passwords** for each user
- ❌ **Never commit passwords** to source control
- ❌ **Don't share passwords** between users

### 2. Use SSH Keys When Possible
```bash
# Generate SSH key pair
ssh-keygen -t rsa -b 4096 -f sftp_key

# Add public key to Azure local user
# Keep private key secure
```

### 3. Least Privilege Principle
- Only grant necessary permissions
- Create separate users for different applications/purposes
- Example: Read-only user for downloads:
  ```csharp
  Permissions = "rl" // Read and List only
  ```

### 4. Monitor and Audit
- Enable diagnostic logging on the storage account
- Monitor SFTP connections and data transfers
- Review local users periodically and remove unused ones

### 5. Network Security
- Use **Azure Private Endpoints** to restrict access to your virtual network
- Configure **firewall rules** to allow only specific IP addresses
- Consider **Azure Front Door** or **Application Gateway** for additional security

---

## 💰 Cost Considerations

### SFTP Hourly Cost
- **~$0.06 per hour** (~$44/month) when SFTP is enabled
- Charged regardless of usage
- **Best practice**: Disable SFTP when not actively transferring files

### Disable SFTP via Azure CLI
```bash
az storage account update \
  --name mystoragesftp001 \
  --resource-group my-learning-rg \
  --enable-sftp false
```

### Storage Costs
- Standard blob storage charges apply
- Transaction costs (PUT, GET, LIST operations)
- Data egress charges for downloads

### Cost Optimization Tips
- ✅ Disable SFTP between transfer sessions
- ✅ Use lifecycle management to move old data to cool/archive tiers
- ✅ Choose appropriate redundancy (LRS for dev/test)
- ✅ Monitor usage with Azure Cost Management

---

## 🛠️ Code Structure Explained

### AzureStorageSftpManager.cs

**Purpose:** Encapsulates all Azure Storage SFTP operations

**Key Methods:**

#### 1. `EnableSftpAsync()`
```csharp
public async Task<bool> EnableSftpAsync()
```
- Validates HNS is enabled
- Checks if SFTP is already enabled
- Updates storage account to enable SFTP
- Uses `StorageAccountPatch` to modify account properties

**Azure SDK Used:**
- `Azure.ResourceManager.Storage`
- `StorageAccountResource.UpdateAsync()`

---

#### 2. `CreateContainerAndLocalUserAsync()`
```csharp
public async Task<(string Username, string Password)?> CreateContainerAndLocalUserAsync(
	string containerName,
	string localUserName)
```

**Steps:**
1. Validate input names
2. Create blob container via `BlobContainerCollection.CreateOrUpdateAsync()`
3. Create local user with permissions via `StorageAccountLocalUserCollection.CreateOrUpdateAsync()`
4. Generate password via `StorageAccountLocalUserResource.RegeneratePasswordAsync()`

**Azure SDK Used:**
- `Azure.ResourceManager.Storage.Models.StorageAccountLocalUser`
- `Azure.ResourceManager.Storage.Models.StoragePermissionScope`

**Permission Setup:**
```csharp
var permissionScope = new StoragePermissionScope
{
	Permissions = "rwdlc", // Read, Write, Delete, List, Create
	Service = "blob",
	ResourceName = containerName
};

var localUserData = new StorageAccountLocalUser
{
	HasSshPassword = true,
	HomeDirectory = containerName
};
localUserData.PermissionScopes.Add(permissionScope);
```

---

#### 3. `ListContainersAndLocalUsersAsync()`
```csharp
public async Task ListContainersAndLocalUsersAsync()
```

**Steps:**
1. List all blob containers
2. List all local users with their permissions
3. Build a mapping of containers to users
4. Display formatted output

**Azure SDK Used:**
- `BlobServiceResource.GetBlobContainers()`
- `StorageAccountResource.GetStorageAccountLocalUsers()`

---

### Program.cs

**Purpose:** Console application entry point and user interface

**Key Features:**
- Interactive menu system
- Input validation
- Error handling and user-friendly messages
- Authentication via `DefaultAzureCredential`

**DefaultAzureCredential:**
Tries authentication methods in order:
1. **Environment variables** (`AZURE_TENANT_ID`, `AZURE_CLIENT_ID`, `AZURE_CLIENT_SECRET`)
2. **Managed Identity** (if running in Azure)
3. **Visual Studio** credential
4. **Azure CLI** credential (`az login`)
5. **Azure PowerShell** credential

---

## 🐛 Troubleshooting

### Common Errors

#### 1. "Hierarchical Namespace must be enabled"

**Cause:** Storage account doesn't have HNS enabled

**Solution:**
- Create a new storage account with HNS enabled
- Or upgrade existing account (note: cannot be reversed)

```bash
# Upgrade existing account (IRREVERSIBLE!)
az storage account hns-migration start \
  --name mystoragesftp001 \
  --resource-group my-learning-rg \
  --type validation
```

#### 2. Authentication Failed

**Cause:** Not authenticated with Azure

**Solution:**
```bash
# Authenticate with Azure CLI
az login

# Verify authentication
az account show

# List subscriptions
az account list --output table

# Set default subscription
az account set --subscription "subscription-name-or-id"
```

#### 3. Insufficient Permissions

**Cause:** Your Azure account lacks necessary permissions

**Solution:**
- Contact your Azure administrator
- Request **Storage Account Contributor** role
- Or use `--help` to see required permissions

#### 4. Container Name Invalid

**Cause:** Container name doesn't meet Azure naming requirements

**Requirements:**
- 3-63 characters
- Lowercase letters, numbers, hyphens only
- Must start with letter or number
- No consecutive hyphens

**Valid Examples:**
- ✅ `my-data-container`
- ✅ `data001`
- ✅ `user-files-2025`

**Invalid Examples:**
- ❌ `MyDataContainer` (uppercase)
- ❌ `my--data` (consecutive hyphens)
- ❌ `ab` (too short)
- ❌ `-data` (starts with hyphen)

#### 5. SFTP Connection Refused

**Possible Causes:**
- SFTP not enabled on storage account
- Incorrect username format (must be `username.storageaccount`)
- Firewall rules blocking port 22
- Invalid password

**Solution:**
```bash
# Test connectivity
telnet mystoragesftp001.blob.core.windows.net 22

# Verify SFTP is enabled
az storage account show \
  --name mystoragesftp001 \
  --resource-group my-learning-rg \
  --query "isSftpEnabled"
```

---

## 📚 Additional Resources

### Official Documentation
- [SFTP Support in Azure Blob Storage](https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support)
- [Enable SFTP for Azure Blob Storage](https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support-how-to)
- [Azure Storage Local Users](https://learn.microsoft.com/rest/api/storagerp/local-users)
- [Azure Resource Manager Storage SDK](https://learn.microsoft.com/dotnet/api/overview/azure/resourcemanager.storage-readme)

### Related Learning
- [Hierarchical Namespace in Azure Storage](https://learn.microsoft.com/azure/storage/blobs/data-lake-storage-namespace)
- [Azure Storage Security Best Practices](https://learn.microsoft.com/azure/storage/blobs/security-recommendations)
- [DefaultAzureCredential Documentation](https://learn.microsoft.com/dotnet/api/azure.identity.defaultazurecredential)

### Azure CLI Commands Reference
```bash
# Enable SFTP
az storage account update -g <rg> -n <account> --enable-sftp true

# Create local user
az storage account local-user create \
  --account-name <account> \
  -g <rg> \
  -n <username> \
  --has-ssh-password true

# Regenerate password
az storage account local-user regenerate-password \
  --account-name <account> \
  -g <rg> \
  -n <username>

# List local users
az storage account local-user list \
  --account-name <account> \
  -g <rg>

# Delete local user
az storage account local-user delete \
  --account-name <account> \
  -g <rg> \
  -n <username>
```

---

## 🎓 Learning Exercises

### Exercise 1: Basic Setup
1. Create a storage account with HNS enabled
2. Run the application and enable SFTP
3. Create a container and local user
4. Connect via SFTP client and upload a file

### Exercise 2: Multiple Users
1. Create 3 containers: `dev`, `test`, `prod`
2. Create 3 users with different permissions:
   - `dev-user`: Full access to `dev`
   - `test-user`: Read-only access to `test`
   - `prod-user`: Full access to `prod`
3. Test access restrictions

### Exercise 3: SSH Key Authentication
1. Generate an SSH key pair locally
2. Modify the code to support SSH key authentication
3. Create a user with SSH key instead of password
4. Connect using the private key

### Exercise 4: Cost Management
1. Enable SFTP and note the timestamp
2. Perform file transfers
3. Disable SFTP after transfers complete
4. Check Azure Cost Management after 24 hours

---

## 🤝 Contributing

This is an educational project. Feel free to:
- Add new features (e.g., delete user, regenerate password)
- Improve error handling
- Add unit tests
- Enhance documentation

---

## 📄 License

This project is for educational purposes. Use at your own risk in production environments.

---

## 🙋 Need Help?

- Review the **Troubleshooting** section above
- Check Azure Storage documentation
- Open an issue in the repository
- Ask in Azure community forums

---

**Happy Learning! 🎉**
