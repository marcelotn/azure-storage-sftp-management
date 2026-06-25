# Quick Fix: Authentication Error Resolution

## ✅ The Error is Now Fixed!

The application has been updated to properly handle the Azure authentication.

---

## What Was Wrong?

**Original Error:**
```
❌ Failed to create credential: No parameterless constructor defined for type 'Azure.Identity.DefaultAzureCredential'.
```

**Root Cause:**
- Type forwarding issue in .NET 10 with Azure.Identity package
- DefaultAzureCredential exists in both Azure.Core and Azure.Identity assemblies
- The runtime was confused about which type to use

**Solution Applied:**
- Added extern alias to Azure.Identity package
- Used alias to explicitly reference the correct DefaultAzureCredential type
- Now the application correctly creates the credential

---

## How to Use the Application Now

### Step 1: Authenticate with Azure

Choose ONE of these methods:

#### Option A: Azure CLI (Recommended)
```powershell
# Login to Azure
az login

# Verify you're logged in
az account show

# If you have multiple subscriptions, set the correct one:
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

#### Option B: Visual Studio
1. Open Visual Studio 2026
2. Go to **Tools** → **Options**
3. Navigate to **Azure Service Authentication**
4. Sign in with your Azure account

### Step 2: Get Your Azure Details

```powershell
# Get Subscription ID
az account show --query id --output tsv

# List Resource Groups
az group list --query "[].name" --output table

# List Storage Accounts in a Resource Group
az storage account list --resource-group YOUR_RESOURCE_GROUP --query "[].name" --output table
```

### Step 3: Run the Application

```powershell
cd ConsoleApp1
dotnet run
```

### Step 4: Provide Details

When prompted, enter:
```
Subscription ID: [paste your subscription ID]
Resource Group Name: [your resource group]
Storage Account Name: [your storage account]
```

**Example:**
```
Subscription ID: 12345678-1234-1234-1234-123456789abc
Resource Group Name: rg-sftp-demo
Storage Account Name: mystoragesftp001
```

---

## Common Issues After This Fix

### Issue 1: "Authentication failed" (401/403)

**Symptoms:**
```
❌ Authentication failed: Unauthorized
```

**Solution:**
```powershell
# Re-login to Azure
az login

# Verify correct subscription
az account show
```

### Issue 2: "Storage account does not exist"

**Symptoms:**
```
❌ Azure Request Failed: ResourceNotFound
```

**Checklist:**
- ✅ Storage account name is correct (no typos)
- ✅ Storage account is in the specified resource group
- ✅ Storage account is in the specified subscription
- ✅ You have permissions to access the storage account

**Verify:**
```powershell
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP
```

### Issue 3: "Hierarchical Namespace must be enabled"

**Symptoms:**
```
❌ ERROR: Hierarchical Namespace (HNS) must be enabled
```

**Check:**
```powershell
az storage account show \
  --name YOUR_STORAGE_ACCOUNT \
  --resource-group YOUR_RESOURCE_GROUP \
  --query "isHnsEnabled"
```

**If false, you need a storage account with HNS:**
```powershell
# Create new storage account with HNS
az storage account create \
  --name mystoragesftp001 \
  --resource-group my-resource-group \
  --location eastus \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true
```

---

## Verification Test

After fixing, test the application:

```powershell
# 1. Login
az login

# 2. Run application
cd ConsoleApp1
dotnet run

# 3. When prompted, enter valid details

# 4. You should see:
# ✅ Credential created successfully
# 🔐 Testing Azure authentication...
# ✅ Successfully authenticated to subscription: [Your Subscription Name]
```

---

## Pre-Flight Checklist

Before running the application, verify:

- [ ] Authenticated with Azure (`az login` OR Visual Studio)
- [ ] Have valid Subscription ID
- [ ] Resource group exists
- [ ] Storage account exists in that resource group
- [ ] Storage account has Hierarchical Namespace (HNS) enabled
- [ ] You have permissions (Contributor or Storage Account Contributor)
- [ ] Network connectivity to Azure (no firewall blocking)

---

## Quick Commands Reference

### Authentication
```powershell
# Login
az login

# List subscriptions
az account list --output table

# Set subscription
az account set --subscription "SUBSCRIPTION_ID_OR_NAME"

# Show current account
az account show
```

### Get Configuration Details
```powershell
# Subscription ID
az account show --query id -o tsv

# Resource Groups
az group list --query "[].name" -o tsv

# Storage Accounts
az storage account list -g RESOURCE_GROUP --query "[].name" -o tsv

# Check HNS Status
az storage account show -n STORAGE_ACCOUNT -g RESOURCE_GROUP --query "isHnsEnabled"

# Check SFTP Status
az storage account show -n STORAGE_ACCOUNT -g RESOURCE_GROUP --query "isSftpEnabled"
```

### Create Storage Account (if needed)
```powershell
az storage account create \
  --name mystoragesftp$RANDOM \
  --resource-group my-resource-group \
  --location eastus \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true
```

---

## Application Features

Once authentication is working, you can:

1. **Enable SFTP** - Activate SFTP on storage account
2. **Create Container & User** - Create container + SFTP user + password
3. **List Resources** - View all containers and users
4. **Regenerate Password** - Generate new password for existing user
5. **Exit** - Close application

---

## Need More Help?

Refer to these documents:
- **TROUBLESHOOTING.md** - Comprehensive troubleshooting guide
- **README.md** - Complete application documentation
- **QUICKSTART.md** - Quick setup guide
- **CHEATSHEET.md** - Quick reference commands

---

## Technical Details (For Developers)

### What Changed in the Code

#### Before (Broken):
```csharp
using Azure.Identity;

// This caused ambiguity
var credential = new DefaultAzureCredential();
```

#### After (Fixed):
```csharp
extern alias AzureIdentity;
using DefaultAzureCredential = AzureIdentity::Azure.Identity.DefaultAzureCredential;

// Now explicitly uses the correct type
var credential = new DefaultAzureCredential();
```

#### Project File Change:
```xml
<PackageReference Include="Azure.Identity" Version="1.15.0">
  <Aliases>AzureIdentity</Aliases>
</PackageReference>
```

This uses extern alias to disambiguate between the type-forwarded DefaultAzureCredential in Azure.Core and the actual implementation in Azure.Identity.

---

**Status: ✅ Fixed and Ready to Use**

You can now run the application without the credential creation error!
