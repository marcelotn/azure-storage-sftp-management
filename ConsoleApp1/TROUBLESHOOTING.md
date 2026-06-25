# Troubleshooting Guide - Common Errors and Solutions

## Authentication Errors

### Error: "Failed to create credential"

**Symptoms:**
```
❌ Failed to create credential: [error message]
```

**Causes:**
- Azure.Identity package not properly installed
- .NET runtime issue

**Solutions:**
1. **Restore NuGet packages:**
   ```powershell
   dotnet restore
   dotnet build
   ```

2. **Verify package installation:**
   ```powershell
   dotnet list package
   # Should show Azure.Identity 1.15.0
   ```

3. **Clean and rebuild:**
   ```powershell
   dotnet clean
   dotnet build
   ```

---

### Error: "Authentication failed" (401/403)

**Symptoms:**
```
❌ Authentication failed: Unauthorized / Forbidden
```

**Causes:**
- Not logged in to Azure
- Wrong subscription
- Insufficient permissions

**Solutions:**

#### Solution 1: Azure CLI Login
```powershell
# Login to Azure
az login

# List subscriptions
az account list --output table

# Set correct subscription
az account set --subscription "YOUR_SUBSCRIPTION_ID_OR_NAME"

# Verify current subscription
az account show
```

#### Solution 2: Visual Studio Login
1. Open Visual Studio
2. Go to **Tools** → **Options**
3. Navigate to **Azure Service Authentication**
4. Click **Account Selection**
5. Sign in with your Azure account
6. Select the correct subscription

#### Solution 3: Verify Permissions
```powershell
# Check your role assignments
az role assignment list --assignee your.email@domain.com --output table

# You need one of:
# - Owner
# - Contributor
# - Storage Account Contributor
```

---

### Error: "Failed to connect to Azure"

**Symptoms:**
```
❌ Failed to connect to Azure: [error message]
```

**Possible Causes & Solutions:**

#### 1. Invalid Subscription ID
**Check:**
```powershell
# List all subscriptions
az account list --query "[].{Name:name, ID:id}" --output table
```

**Format:** Subscription ID should be a GUID like:
```
12345678-1234-1234-1234-123456789abc
```

#### 2. Network Connectivity
**Test:**
```powershell
# Test Azure connectivity
Test-NetConnection management.azure.com -Port 443

# Or using curl
curl https://management.azure.com
```

**Solutions:**
- Check firewall settings
- Verify VPN connection (if required)
- Check proxy settings

#### 3. Azure Service Outage
**Check:**
- Visit: https://status.azure.com
- Check for service health alerts in Azure Portal

---

## Storage Account Errors

### Error: "Storage account does not exist"

**Symptoms:**
```
❌ Azure Request Failed: The specified resource does not exist
   Error Code: ResourceNotFound
```

**Solutions:**

#### Verify Storage Account Exists
```powershell
# List storage accounts in resource group
az storage account list \
  --resource-group YOUR_RESOURCE_GROUP \
  --query "[].{Name:name, Location:location, Kind:kind}" \
  --output table

# Check specific storage account
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP
```

#### Common Mistakes:
- ❌ Storage account name with uppercase letters (must be lowercase)
- ❌ Storage account name with hyphens or underscores (not allowed)
- ❌ Wrong resource group name
- ❌ Storage account in different subscription

---

### Error: "Hierarchical Namespace must be enabled"

**Symptoms:**
```
❌ ERROR: Hierarchical Namespace (HNS) must be enabled on the storage account.
```

**Cause:**
SFTP requires storage accounts with Data Lake Storage Gen2 (Hierarchical Namespace) enabled.

**Check if HNS is enabled:**
```powershell
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP \
  --query "isHnsEnabled"
```

**Solution:**

⚠️ **WARNING:** HNS **CANNOT** be enabled on existing storage accounts without HNS.

**Option 1: Create New Storage Account with HNS**
```powershell
az storage account create \
  --name mystoragesftp001 \
  --resource-group my-resource-group \
  --location eastus \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true
```

**Option 2: Upgrade Existing Account (If Supported)**
```powershell
# Check if upgrade is available (limited scenarios)
az storage account hns-migration start \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP \
  --type validation

# If validation passes, start migration
az storage account hns-migration start \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP \
  --type upgrade
```

⚠️ **Note:** Upgrade is **irreversible** and not available for all account types.

---

### Error: "Insufficient permissions"

**Symptoms:**
```
❌ Azure Request Failed: The client does not have authorization to perform action
   Error Code: AuthorizationFailed
```

**Required Permissions:**
- **Reader** role on subscription/resource group (minimum)
- **Storage Account Contributor** role on storage account (for SFTP operations)
- Or **Owner**/**Contributor** on storage account

**Check Current Permissions:**
```powershell
# Check role assignments on storage account
az role assignment list \
  --scope "/subscriptions/{subscription-id}/resourceGroups/{rg-name}/providers/Microsoft.Storage/storageAccounts/{account-name}" \
  --assignee your.email@domain.com \
  --output table
```

**Grant Required Permissions:**
```powershell
# Grant Storage Account Contributor role
az role assignment create \
  --assignee your.email@domain.com \
  --role "Storage Account Contributor" \
  --scope "/subscriptions/{subscription-id}/resourceGroups/{rg-name}/providers/Microsoft.Storage/storageAccounts/{account-name}"
```

---

## Application-Specific Errors

### Error: "Container name invalid"

**Symptoms:**
```
❌ Invalid container name. Must be 3-63 characters, lowercase letters, numbers, and hyphens.
```

**Container Naming Rules:**
- 3-63 characters
- Lowercase letters (a-z), numbers (0-9), hyphens (-)
- Must start with letter or number
- No consecutive hyphens

**Valid Examples:**
- ✅ `my-data-container`
- ✅ `data001`
- ✅ `user-files-2025`

**Invalid Examples:**
- ❌ `MyDataContainer` (uppercase)
- ❌ `my--data` (consecutive hyphens)
- ❌ `-data` (starts with hyphen)
- ❌ `ab` (too short)

---

### Error: "User name invalid"

**Symptoms:**
```
❌ Invalid user name. Must be 3-64 characters.
```

**User Naming Rules:**
- 3-64 characters
- Lowercase letters and numbers only
- Must be unique within storage account

**Valid Examples:**
- ✅ `sftpuser01`
- ✅ `johndoe123`
- ✅ `datauploader`

**Invalid Examples:**
- ❌ `ab` (too short)
- ❌ `user@domain` (special characters)
- ❌ `user-name` (hyphens not allowed)

---

### Error: "Local user does not exist" (Option 4)

**Symptoms:**
```
❌ Local user 'username' does not exist.
   Use option 3 to list all existing users.
```

**Solutions:**

1. **List existing users:**
   - Run the application
   - Select Option 3
   - Check the exact username spelling

2. **Common mistakes:**
   - Typo in username
   - Case sensitivity (even though should be lowercase)
   - User was deleted

3. **Verify via Azure CLI:**
   ```powershell
   az storage account local-user list \
	 --account-name YOUR_STORAGE_ACCOUNT \
	 --resource-group YOUR_RESOURCE_GROUP \
	 --query "[].{Name:name}" \
	 --output table
   ```

---

## Input/Configuration Errors

### Error: "All fields are required"

**Symptoms:**
```
❌ All fields are required. Exiting...
```

**Cause:**
Empty or whitespace-only input for subscription ID, resource group, or storage account name.

**Solution:**
Ensure all three fields have valid values:

```
Subscription ID: 12345678-1234-1234-1234-123456789abc
Resource Group Name: my-resource-group
Storage Account Name: mystorageaccount
```

**Get Your Values:**
```powershell
# Get subscription ID
az account show --query id --output tsv

# List resource groups
az group list --query "[].name" --output tsv

# List storage accounts
az storage account list --query "[].name" --output tsv
```

---

## Network Errors

### Error: Timeout or "Unable to connect"

**Possible Causes:**

1. **Firewall blocking Azure endpoints**
   ```powershell
   # Test connectivity
   Test-NetConnection management.azure.com -Port 443
   Test-NetConnection login.microsoftonline.com -Port 443
   ```

2. **Proxy configuration**
   ```powershell
   # Set proxy if required
   $env:HTTPS_PROXY = "http://proxy.company.com:8080"
   ```

3. **VPN required**
   - Connect to corporate VPN if accessing private endpoints

---

## Common Workflow Issues

### Issue: "Can't connect via SFTP after creating user"

**Checklist:**

1. ✅ **SFTP is enabled on storage account**
   ```powershell
   az storage account show \
	 --name YOUR_STORAGE_ACCOUNT \
	 --resource-group YOUR_RESOURCE_GROUP \
	 --query "isSftpEnabled"
   ```

2. ✅ **Using correct username format**
   ```
   Correct: sftpuser01.mystorageaccount@mystorageaccount.blob.core.windows.net
   Wrong:   sftpuser01@mystorageaccount.blob.core.windows.net
   ```

3. ✅ **Using the generated password exactly**
   - Password is 32+ characters
   - Case-sensitive
   - No extra spaces

4. ✅ **Port 22 is open**
   ```powershell
   Test-NetConnection mystorageaccount.blob.core.windows.net -Port 22
   ```

5. ✅ **Firewall allows SFTP traffic**
   - Check storage account firewall rules
   - Check network security groups (if using private endpoints)

---

## Quick Diagnostic Commands

### Full Azure Environment Check
```powershell
# 1. Check Azure CLI version
az --version

# 2. Check authentication
az account show

# 3. List subscriptions
az account list --output table

# 4. Test storage account access
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP

# 5. Check SFTP status
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP \
  --query "{Name:name, SFTP:isSftpEnabled, HNS:isHnsEnabled}"

# 6. List local users
az storage account local-user list \
  --account-name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP
```

### Application Diagnostic Steps

1. **Verify .NET version:**
   ```powershell
   dotnet --version
   # Should be 10.0 or later
   ```

2. **Check NuGet packages:**
   ```powershell
   cd ConsoleApp1
   dotnet list package
   ```

3. **Clean rebuild:**
   ```powershell
   dotnet clean
   dotnet restore
   dotnet build
   ```

4. **Run with verbose logging:**
   ```powershell
   $env:AZURE_LOG_LEVEL = "verbose"
   dotnet run
   ```

---

## Getting Additional Help

### Enable Diagnostic Logging

Add this to your code temporarily for more details:

```csharp
// In Program.cs, after creating credential:
try
{
	var token = await credential.GetTokenAsync(
		new Azure.Core.TokenRequestContext(new[] { "https://management.azure.com/.default" }),
		CancellationToken.None);
	Console.WriteLine("✅ Token acquired successfully");
}
catch (Exception ex)
{
	Console.WriteLine($"❌ Token acquisition failed: {ex}");
}
```

### Collect Information for Support

If issues persist, collect:

1. **Error message** (full text)
2. **Azure CLI version:** `az --version`
3. **Dotnet version:** `dotnet --version`
4. **Authentication method used:** (Azure CLI / Visual Studio / etc.)
5. **Subscription ID** (first and last 4 characters only)
6. **Storage account type:** (Standard/Premium, v1/v2/BlockBlobStorage)
7. **HNS enabled:** (yes/no)

---

## Prevention - Best Practices

### Before Running the Application

1. ✅ Authenticate with Azure: `az login`
2. ✅ Set correct subscription: `az account set --subscription "..."`
3. ✅ Verify storage account exists: `az storage account show ...`
4. ✅ Check HNS is enabled: `az storage account show --query "isHnsEnabled"`
5. ✅ Verify permissions: `az role assignment list ...`
6. ✅ Test network connectivity: `Test-NetConnection management.azure.com -Port 443`

### During Development

1. ✅ Keep Azure CLI updated: `az upgrade`
2. ✅ Use lowercase for storage account and container names
3. ✅ Save generated passwords immediately
4. ✅ Test in a dev/test subscription first
5. ✅ Enable diagnostic logging for troubleshooting

---

## Still Having Issues?

1. **Review the README.md** - Complete documentation
2. **Check QUICKSTART.md** - Setup guide
3. **Review ARCHITECTURE.md** - Technical details
4. **Azure Storage SFTP docs:** https://learn.microsoft.com/azure/storage/blobs/secure-file-transfer-protocol-support
5. **Azure CLI docs:** https://learn.microsoft.com/cli/azure/

---

**Last Updated:** 2025-01-15
