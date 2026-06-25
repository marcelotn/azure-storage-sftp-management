# Azure Storage SFTP - Quick Reference Cheat Sheet

## 📋 Prerequisites Checklist

- [ ] Azure subscription
- [ ] Storage account with Hierarchical Namespace (HNS) enabled
- [ ] Authenticated with Azure (az login or Visual Studio)
- [ ] .NET 10.0 SDK installed

---

## 🚀 Quick Setup (Azure CLI)

```bash
# Variables
RG="sftp-demo-rg"
STORAGE="sftpdemo$RANDOM"
LOCATION="eastus"

# Create resource group
az group create --name $RG --location $LOCATION

# Create storage account with HNS
az storage account create \
  --name $STORAGE \
  --resource-group $RG \
  --location $LOCATION \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true

# Get subscription ID
az account show --query id -o tsv
```

---

## 🔧 Application Commands

```bash
# Navigate to project
cd ConsoleApp1

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run
```

---

## 📝 Menu Options

| Option | Description | What It Does |
|--------|-------------|--------------|
| **1** | Enable SFTP | Activates SFTP on storage account |
| **2** | Create Container & User | Creates container + SFTP user + password |
| **3** | List Resources | Shows containers, users, permissions |
| **4** | Regenerate Password | Regenerates password for existing user |
| **5** | Delete Local User | ✨ Permanently deletes SFTP user |
| **6** | Delete Container | ✨ Permanently deletes container & data |
| **7** | Exit | Closes application |

---

## 🔐 SFTP Connection

### Format
```
sftp username.storageaccount@storageaccount.blob.core.windows.net
```

### Example
```bash
sftp sftpuser01.mystorage@mystorage.blob.core.windows.net
# When prompted, enter the generated password
```

### WinSCP
- **Host**: `mystorage.blob.core.windows.net`
- **Port**: `22`
- **User**: `sftpuser01.mystorage`
- **Password**: [generated password]

### FileZilla
- **Host**: `sftp://mystorage.blob.core.windows.net`
- **User**: `sftpuser01.mystorage`
- **Password**: [generated password]
- **Port**: `22`

---

## 🔑 Permission Codes

| Code | Permission | Description |
|------|------------|-------------|
| **r** | Read | Read blob content |
| **w** | Write | Modify blob content |
| **d** | Delete | Delete blobs |
| **l** | List | List blobs in container |
| **c** | Create | Create new blobs |

### Common Combinations
- `rwdlc` = **Full access** (all permissions)
- `rl` = **Read-only** (read and list)
- `wc` = **Write-only** (write and create)
- `rld` = **Read with delete** (no write/create)

---

## 💰 Cost Quick Facts

| Item | Cost | Notes |
|------|------|-------|
| SFTP Enabled | ~$0.06/hour | ~$44/month, charged when enabled |
| SFTP Disabled | $0.00 | No charge when disabled |
| Storage | Variable | Standard blob storage rates |
| Transactions | Variable | PUT, GET, LIST operations |

### Cost Optimization
```bash
# Disable SFTP when not in use
az storage account update \
  --name $STORAGE \
  --resource-group $RG \
  --enable-sftp false
```

---

## 🐛 Common Errors & Fixes

### "Authentication failed"
```bash
# Solution: Login to Azure
az login
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

### "HNS must be enabled"
```bash
# Solution: HNS cannot be enabled on existing accounts without HNS
# You must create a new storage account with HNS enabled
```

### "Container name invalid"
- Must be 3-63 characters
- Lowercase letters, numbers, hyphens only
- Must start with letter or number

**Valid**: `my-data-123`, `user-files`, `container001`  
**Invalid**: `MyData`, `my--data`, `-data`, `ab`

### "SFTP connection refused"
1. Verify SFTP is enabled: `az storage account show -n $STORAGE -g $RG --query isSftpEnabled`
2. Check username format: `username.storageaccount@storageaccount.blob.core.windows.net`
3. Verify password (cannot retrieve - must regenerate if lost)

---

## 📊 Azure CLI Commands Reference

### Storage Account
```bash
# Show account details
az storage account show -n $STORAGE -g $RG

# Check if SFTP enabled
az storage account show -n $STORAGE -g $RG --query isSftpEnabled

# Enable SFTP
az storage account update -n $STORAGE -g $RG --enable-sftp true

# Disable SFTP
az storage account update -n $STORAGE -g $RG --enable-sftp false
```

### Local Users
```bash
# Create local user
az storage account local-user create \
  --account-name $STORAGE \
  -g $RG \
  -n sftpuser \
  --has-ssh-password true

# Regenerate password
az storage account local-user regenerate-password \
  --account-name $STORAGE \
  -g $RG \
  -n sftpuser

# List local users
az storage account local-user list \
  --account-name $STORAGE \
  -g $RG

# Delete local user ✨ NEW
az storage account local-user delete \
  --account-name $STORAGE \
  -g $RG \
  -n sftpuser
```

### Containers
```bash
# List containers
az storage container list \
  --account-name $STORAGE \
  --auth-mode login

# Create container
az storage container create \
  --name mycontainer \
  --account-name $STORAGE \
  --auth-mode login

# Delete container ✨ NEW
az storage container delete \
  --name mycontainer \
  --account-name $STORAGE \
  --auth-mode login
```

---

## 🔍 Validation Checklist

Before using the application:
- [ ] Storage account exists
- [ ] HNS is enabled on storage account
- [ ] You have Contributor or Storage Account Contributor role
- [ ] Authenticated with Azure (az account show works)
- [ ] Subscription ID is correct
- [ ] Resource group name is correct
- [ ] Storage account name is correct

---

## 📞 Getting Help

### Documentation
- **README.md** - Comprehensive guide
- **QUICKSTART.md** - 5-minute setup
- **ARCHITECTURE.md** - Technical deep dive
- **PROJECT_SUMMARY.md** - Complete overview

### Official Resources
- [SFTP Support Overview](https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support)
- [Enable SFTP](https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support-how-to)
- [Authorize Access](https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support-authorize-access)
- [Azure SDK for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/resourcemanager.storage-readme)

### Troubleshooting Steps
1. Check authentication: `az account show`
2. Verify resources: `az storage account show`
3. Check SFTP status: Query `isSftpEnabled`
4. Review error messages in application
5. Consult README.md troubleshooting section

---

## 🧪 Testing Checklist

### Basic Flow
- [ ] Run application
- [ ] Provide valid Azure details
- [ ] Enable SFTP (Option 1)
- [ ] Create container and user (Option 2)
- [ ] Save generated password
- [ ] List resources (Option 3)
- [ ] Connect via SFTP client
- [ ] Upload a file
- [ ] Download a file
- [ ] List files
- [ ] Disconnect

### Advanced Testing
- [ ] Create multiple users
- [ ] Test different permission combinations
- [ ] Verify read-only access
- [ ] Test SSH key authentication (manual)
- [ ] Test multiple containers per user
- [ ] Test user with no permissions (should fail to connect)

---

## 🧹 Cleanup

### Keep Storage, Disable SFTP
```bash
az storage account update -n $STORAGE -g $RG --enable-sftp false
```

### Delete Everything
```bash
az group delete --name $RG --yes --no-wait
```

---

## 💡 Pro Tips

1. **Save passwords immediately** - Can't retrieve later
2. **Use SSH keys in production** - More secure than passwords
3. **Disable SFTP between sessions** - Save ~$44/month
4. **Use descriptive container names** - Easier to manage
5. **Create read-only users** - For download-only scenarios
6. **Test with small files first** - Verify connectivity
7. **Monitor costs** - Use Azure Cost Management
8. **Enable logging** - For audit and debugging

---

## 📏 Naming Rules

### Containers
- 3-63 characters
- Lowercase letters, numbers, hyphens
- Start with letter or number
- No consecutive hyphens

### Local Users
- 3-64 characters
- Lowercase letters and numbers only
- Must be unique within storage account

### Storage Accounts
- 3-24 characters
- Lowercase letters and numbers only
- Globally unique across all Azure

---

## 🎓 Learning Path

1. **Beginner**: Run application, follow QUICKSTART.md
2. **Intermediate**: Read README.md, understand concepts
3. **Advanced**: Study ARCHITECTURE.md, extend features
4. **Expert**: Implement SSH keys, ACLs, custom scenarios

---

## ✨ Delete Operations Quick Reference

### Delete User Workflow
```
1. List users → Option 3
2. Delete user → Option 5
3. Enter username → testuser
4. Confirm → y
5. ✅ User deleted, access revoked
```

### Delete Container Workflow
```
1. List containers → Option 3
2. BACKUP DATA FIRST! 💾
3. Delete container → Option 6
4. Enter name → mycontainer
5. Type name again → mycontainer
6. ✅ Container and data deleted
```

### Safety Checklist Before Deleting

**User Deletion:**
- [ ] User is no longer needed
- [ ] No active SFTP sessions
- [ ] Team notified

**Container Deletion:**
- [ ] Data backed up ✅ CRITICAL
- [ ] No production data
- [ ] Team approval obtained
- [ ] Related users deleted first

---

**Print this cheat sheet for quick reference while working with the application!** 📄
