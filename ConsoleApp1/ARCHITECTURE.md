# Architecture and Design Document

## 🏗️ System Architecture

### High-Level Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                      Console Application                        │
│                         (Program.cs)                            │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              User Interface Layer                        │  │
│  │  • Menu System                                           │  │
│  │  • Input Validation                                      │  │
│  │  • Output Formatting                                     │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            │                                    │
│                            ▼                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │          Business Logic Layer                            │  │
│  │         (AzureStorageSftpManager.cs)                     │  │
│  │  • Enable SFTP                                           │  │
│  │  • Create Container & User                               │  │
│  │  • List Resources                                        │  │
│  │  • Permission Management                                 │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            │                                    │
│                            ▼                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │            Azure SDK Layer                               │  │
│  │  • Azure.Identity (DefaultAzureCredential)               │  │
│  │  • Azure.ResourceManager (ARM Client)                    │  │
│  │  • Azure.ResourceManager.Storage                         │  │
│  │  • Azure.Storage.Blobs                                   │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
							│
							▼
			┌───────────────────────────────┐
			│     Azure Authentication      │
			│  (DefaultAzureCredential)     │
			│                               │
			│  Tries in order:              │
			│  1. Environment Variables     │
			│  2. Managed Identity          │
			│  3. Visual Studio             │
			│  4. Azure CLI                 │
			│  5. Azure PowerShell          │
			└───────────────────────────────┘
							│
							▼
┌─────────────────────────────────────────────────────────────────┐
│                     Azure Cloud                                 │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │          Azure Resource Manager (ARM)                    │  │
│  │  • Subscription Management                               │  │
│  │  • Resource Group Operations                             │  │
│  │  • Storage Account Configuration                         │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            │                                    │
│                            ▼                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │          Storage Account Resource Provider               │  │
│  │  • Storage Account Properties                            │  │
│  │  • SFTP Enable/Disable                                   │  │
│  │  • Local User Management                                 │  │
│  │  • Blob Service Configuration                            │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            │                                    │
│                            ▼                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │             Storage Account                              │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Blob Service (with HNS enabled)                   │  │  │
│  │  │                                                    │  │  │
│  │  │  ┌──────────────┐  ┌──────────────┐              │  │  │
│  │  │  │  Container 1 │  │  Container 2 │              │  │  │
│  │  │  │              │  │              │              │  │  │
│  │  │  │  • Blobs     │  │  • Blobs     │    ...       │  │  │
│  │  │  │  • ACLs      │  │  • ACLs      │              │  │  │
│  │  │  └──────────────┘  └──────────────┘              │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  SFTP Service (Port 22)                            │  │  │
│  │  │  • Local User Authentication                       │  │  │
│  │  │  • Password & SSH Key Validation                   │  │  │
│  │  │  • Permission Enforcement                          │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Local Users (up to 50,000)                        │  │  │
│  │  │  • User 1: Password, SSH Keys, Permissions         │  │  │
│  │  │  • User 2: Password, SSH Keys, Permissions         │  │  │
│  │  │  • ...                                             │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
							│
							▼
				  ┌──────────────────┐
				  │  SFTP Clients    │
				  │  • WinSCP        │
				  │  • FileZilla     │
				  │  • Command Line  │
				  │  • Custom Apps   │
				  └──────────────────┘
```

---

## 🔄 Data Flow Diagrams

### Flow 1: Enable SFTP

```
User → Program.cs → AzureStorageSftpManager
							│
							▼
					GetStorageAccountAsync()
							│
							▼
			  Check: Is HNS enabled? ──No──> Error Message
							│
						   Yes
							▼
			  Check: Is SFTP already enabled?
							│
				 ┌──────────┴───────────┐
				Yes                    No
				 │                      │
				 ▼                      ▼
		 "Already enabled"    Update Storage Account
							  (IsSftpEnabled = true)
									   │
									   ▼
							  Wait for completion
									   │
									   ▼
							  Success message
							  with SFTP endpoint
```

### Flow 2: Create Container and Local User

```
User Input → Container Name, User Name
					│
					▼
			Validate inputs
					│
					▼
		Create Blob Container
					│
					▼
		Define Permission Scope
		(rwdlc on container)
					│
					▼
		Create LocalUser object
		• HasSshPassword = true
		• HomeDirectory = container
		• PermissionScopes = [scope]
					│
					▼
	StorageAccountLocalUserCollection
		  .CreateOrUpdateAsync()
					│
					▼
		LocalUser created
					│
					▼
	RegeneratePasswordAsync()
					│
					▼
	 Azure generates 32+ char password
					│
					▼
		Return username & password
					│
					▼
		Display connection details
```

### Flow 3: List Containers and Users

```
User Request
	 │
	 ▼
Get Storage Account
	 │
	 ├─────────────────────────────────┐
	 │                                 │
	 ▼                                 ▼
List Containers              List Local Users
	 │                                 │
	 ▼                                 ▼
For each container:          For each user:
• Name                      • Name
• Created date              • Home directory
• Public access             • Auth methods
							• Permission scopes
	 │                                 │
	 └─────────────────────────────────┘
					 │
					 ▼
		Build Container → User mapping
					 │
					 ▼
			Display formatted output
```

---

## 🗂️ Class Structure

### Program.cs

**Responsibility:** Console UI and user interaction

**Key Methods:**
- `Main()`: Entry point, authentication, menu loop
- `ShowMenu()`: Display menu options
- `CreateContainerAndUser()`: Handle user input for option 2

**Design Patterns:**
- **Console UI Pattern**: Simple menu-driven interface
- **Input Validation**: Validate before calling business logic
- **Error Handling**: Try-catch with user-friendly messages

---

### AzureStorageSftpManager.cs

**Responsibility:** Azure SFTP operations business logic

**Properties:**
```csharp
private readonly ArmClient _armClient;
private readonly string _subscriptionId;
private readonly string _resourceGroupName;
private readonly string _storageAccountName;
```

**Public Methods:**

| Method | Return Type | Purpose |
|--------|-------------|---------|
| `EnableSftpAsync()` | `Task<bool>` | Enable SFTP on storage account |
| `CreateContainerAndLocalUserAsync()` | `Task<(string, string)?>` | Create container + user + password |
| `ListContainersAndLocalUsersAsync()` | `Task` | Display all containers and users |

**Private Helper Methods:**

| Method | Return Type | Purpose |
|--------|-------------|---------|
| `GetStorageAccountAsync()` | `Task<StorageAccountResource>` | Get storage account ARM resource |
| `CreateContainerAsync()` | `Task<bool>` | Create blob container |
| `ValidateContainerName()` | `bool` | Validate container naming rules |
| `ValidateLocalUserName()` | `bool` | Validate user naming rules |
| `ParsePermissions()` | `string` | Convert permission codes to readable text |

**Design Patterns:**
- **Single Responsibility**: Each method has one clear purpose
- **Dependency Injection**: Constructor accepts credential parameter
- **Async/Await**: All I/O operations are asynchronous
- **Resource Management**: Proper disposal via using statements
- **Error Handling**: Try-catch with detailed error messages

---

## 🔐 Authentication Flow

### DefaultAzureCredential Chain

```
Application Start
	   │
	   ▼
DefaultAzureCredential
	   │
	   ▼
┌──────────────────────────────────────────────┐
│ Try 1: EnvironmentCredential                │
│ • AZURE_TENANT_ID                            │
│ • AZURE_CLIENT_ID                            │
│ • AZURE_CLIENT_SECRET                        │
└──────────────────────────────────────────────┘
	   │
	  Fail
	   ▼
┌──────────────────────────────────────────────┐
│ Try 2: ManagedIdentityCredential            │
│ • System-assigned identity                   │
│ • User-assigned identity                     │
│ (Only works in Azure services)               │
└──────────────────────────────────────────────┘
	   │
	  Fail
	   ▼
┌──────────────────────────────────────────────┐
│ Try 3: VisualStudioCredential               │
│ • VS 2019/2022/2026 credentials              │
│ • Tools → Options → Azure Auth               │
└──────────────────────────────────────────────┘
	   │
	  Fail
	   ▼
┌──────────────────────────────────────────────┐
│ Try 4: AzureCliCredential                   │
│ • `az login` credentials                     │
│ • Stored in %USERPROFILE%\.azure             │
└──────────────────────────────────────────────┘
	   │
	  Fail
	   ▼
┌──────────────────────────────────────────────┐
│ Try 5: AzurePowerShellCredential             │
│ • `Connect-AzAccount` credentials            │
└──────────────────────────────────────────────┘
	   │
	  Fail
	   ▼
   All Failed
	   │
	   ▼
AuthenticationFailedException
```

---

## 🔄 SFTP Permission Model

### Permission Scope Structure

```
StoragePermissionScope
├── Permissions: "rwdlc"
│   ├── r: Read blob content
│   ├── w: Write/modify blob content
│   ├── d: Delete blobs
│   ├── l: List blobs in container
│   └── c: Create new blobs
├── Service: "blob"
└── ResourceName: "container-name"
```

### Local User Configuration

```
StorageAccountLocalUser
├── Name: "username" (3-64 chars)
├── HasSshPassword: true/false
├── HasSshKey: true/false
├── HomeDirectory: "/container-name"
├── PermissionScopes: []
│   ├── Scope 1 (container 1)
│   ├── Scope 2 (container 2)
│   └── ...
└── SshAuthorizedKeys: []
	├── Key 1
	├── Key 2
	└── ... (max 10)
```

### Example: Multi-Container User

```csharp
// User with different permissions on 3 containers

var user = new StorageAccountLocalUser
{
	HasSshPassword = true,
	HomeDirectory = "data-container"
};

// Full access to data-container
user.PermissionScopes.Add(new StoragePermissionScope
{
	Permissions = "rwdlc",
	Service = "blob",
	ResourceName = "data-container"
});

// Read-only access to archive-container
user.PermissionScopes.Add(new StoragePermissionScope
{
	Permissions = "rl",
	Service = "blob",
	ResourceName = "archive-container"
});

// Write-only access to upload-container
user.PermissionScopes.Add(new StoragePermissionScope
{
	Permissions = "wc",
	Service = "blob",
	ResourceName = "upload-container"
});
```

---

## 📊 Azure Resource Hierarchy

```
Azure Subscription
└── Resource Group
	└── Storage Account (with HNS enabled)
		├── Properties
		│   ├── IsSftpEnabled: true
		│   ├── IsHnsEnabled: true
		│   └── CreationTime
		├── Blob Service
		│   ├── Container 1
		│   │   ├── Blob 1
		│   │   ├── Blob 2
		│   │   └── ...
		│   ├── Container 2
		│   └── ...
		├── SFTP Service (Port 22)
		│   ├── Endpoint: <account>.blob.core.windows.net
		│   └── Protocol: SSH File Transfer Protocol
		└── Local Users
			├── User 1
			│   ├── HasSshPassword: true
			│   ├── SshPasswordHash: (stored securely)
			│   ├── HasSshKey: true
			│   ├── SshAuthorizedKeys: [key1, key2, ...]
			│   ├── HomeDirectory: /container-name
			│   └── PermissionScopes: [scope1, scope2, ...]
			├── User 2
			└── ...
```

---

## 🔒 Security Architecture

### Security Layers

```
┌────────────────────────────────────────────────────┐
│ Layer 1: Network Security                         │
│ • Azure Firewall                                   │
│ • NSG (Network Security Groups)                    │
│ • Private Endpoints                                │
└────────────────────────────────────────────────────┘
					│
					▼
┌────────────────────────────────────────────────────┐
│ Layer 2: Authentication                            │
│ • SFTP: Local User + Password/SSH Key              │
│ • API: Azure AD + RBAC                             │
└────────────────────────────────────────────────────┘
					│
					▼
┌────────────────────────────────────────────────────┐
│ Layer 3: Authorization                             │
│ • Container-level permissions (rwdlc)              │
│ • ACLs (file/directory level)                      │
│ • RBAC roles (API access)                          │
└────────────────────────────────────────────────────┘
					│
					▼
┌────────────────────────────────────────────────────┐
│ Layer 4: Data Security                             │
│ • Encryption at rest (256-bit AES)                 │
│ • Encryption in transit (TLS 1.2+)                 │
│ • Key management (Azure Key Vault)                 │
└────────────────────────────────────────────────────┘
					│
					▼
┌────────────────────────────────────────────────────┐
│ Layer 5: Monitoring & Auditing                     │
│ • Diagnostic logs                                  │
│ • Azure Monitor                                    │
│ • Storage Analytics                                │
└────────────────────────────────────────────────────┘
```

---

## 🚀 Performance Considerations

### Azure SDK Optimization

**Async Operations:**
```csharp
// ✅ Good: Async all the way
public async Task EnableSftpAsync()
{
	var account = await GetStorageAccountAsync();
	var result = await account.UpdateAsync(...);
}

// ❌ Bad: Blocking on async
public void EnableSftp()
{
	var account = GetStorageAccountAsync().Result; // Blocks thread!
}
```

**Resource Caching:**
```csharp
// ✅ Good: Cache ArmClient
private readonly ArmClient _armClient; // Created once in constructor

// ❌ Bad: Create new client each time
public async Task SomeMethod()
{
	var client = new ArmClient(...); // Expensive!
}
```

### SFTP Connection Limits

- **Concurrent connections**: ~2,000 per storage account
- **Bandwidth**: Depends on storage account performance tier
- **Latency**: Typically 50-100ms for operations

---

## 🧪 Testing Strategy

### Unit Tests (Future Enhancement)

```csharp
[TestClass]
public class AzureStorageSftpManagerTests
{
	[TestMethod]
	public void ValidateContainerName_ValidName_ReturnsTrue()
	{
		// Arrange
		var manager = CreateManager();

		// Act
		var result = manager.ValidateContainerName("my-container");

		// Assert
		Assert.IsTrue(result);
	}

	[TestMethod]
	public void ValidateContainerName_UpperCase_ReturnsFalse()
	{
		// Arrange
		var manager = CreateManager();

		// Act
		var result = manager.ValidateContainerName("MyContainer");

		// Assert
		Assert.IsFalse(result);
	}
}
```

### Integration Tests

```csharp
[TestClass]
public class SftpIntegrationTests
{
	[TestMethod]
	public async Task CreateContainerAndUser_ValidInputs_ReturnsCredentials()
	{
		// Arrange
		var manager = CreateManager();

		// Act
		var result = await manager.CreateContainerAndLocalUserAsync(
			"test-container", 
			"testuser");

		// Assert
		Assert.IsNotNull(result);
		Assert.AreEqual("testuser", result.Value.Username);
		Assert.IsTrue(result.Value.Password.Length >= 32);

		// Cleanup
		await CleanupTestResources();
	}
}
```

---

## 📈 Scalability

### Limits

| Resource | Limit |
|----------|-------|
| Local users per account | 50,000 |
| SSH keys per user | 10 |
| Permission scopes per user | Unlimited |
| Containers per account | Unlimited |
| Concurrent SFTP connections | ~2,000 |

### Horizontal Scaling

```
Multiple Storage Accounts
├── Account 1 (Region: East US)
│   ├── Users: 1-10,000
│   └── Containers: Customer data
├── Account 2 (Region: West US)
│   ├── Users: 10,001-20,000
│   └── Containers: Backup data
└── ...
```

---

## 🔮 Future Enhancements

### Potential Features

1. **SSH Key Management**
   - Add/remove SSH keys for users
   - List keys with fingerprints

2. **User Management**
   - Delete local users
   - Regenerate passwords on demand
   - Update permissions

3. **Advanced Permissions**
   - ACL support (file/directory level)
   - Group management

4. **Monitoring**
   - Display SFTP connection logs
   - Track data transfer metrics
   - Alert on suspicious activity

5. **Batch Operations**
   - Create multiple users from CSV
   - Bulk permission updates

6. **GUI Version**
   - Windows Forms or WPF application
   - Web-based management portal

---

## 📐 Design Decisions

### Why DefaultAzureCredential?

**Pros:**
- ✅ Works in multiple environments (local dev, Azure)
- ✅ No credentials in code
- ✅ Fallback chain for flexibility

**Cons:**
- ❌ Slower (tries multiple methods)
- ❌ Less explicit

**Alternative:**
```csharp
// Explicit credential (production)
var credential = new ClientSecretCredential(
	tenantId, clientId, clientSecret);
```

### Why Azure.ResourceManager.Storage?

**Advantages:**
- Latest Azure SDK for .NET
- Built-in retry policies
- Strongly-typed models
- Async-first design

**Alternative:**
- Legacy `Microsoft.Azure.Management.Storage` (deprecated)
- REST API directly (more complex)

---

**This document provides a deep understanding of how the application is architected and how Azure SFTP works under the hood.**
