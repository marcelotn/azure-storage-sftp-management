# Quick Start Guide - Azure Storage SFTP Manager

## ⚡ 5-Minute Quick Start

### Step 1: Create Storage Account (2 minutes)

```bash
# Login to Azure
az login

# Set variables
RESOURCE_GROUP="sftp-learning-rg"
STORAGE_ACCOUNT="sftplearn$(date +%s)"  # Creates unique name
LOCATION="eastus"

# Create resource group
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create storage account with Hierarchical Namespace
az storage account create \
  --name $STORAGE_ACCOUNT \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --sku Standard_LRS \
  --kind StorageV2 \
  --enable-hierarchical-namespace true

# Get subscription ID
SUBSCRIPTION_ID=$(az account show --query id -o tsv)

# Display your configuration
echo ""
echo "✅ Storage Account Created!"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo "Subscription ID: $SUBSCRIPTION_ID"
echo "Resource Group: $RESOURCE_GROUP"
echo "Storage Account: $STORAGE_ACCOUNT"
echo "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━"
echo ""
echo "Copy these values for the next step!"
```

### Step 2: Run the Application (1 minute)

```bash
# Navigate to project directory
cd ConsoleApp1

# Build and run
dotnet run
```

### Step 3: Configure (1 minute)

When prompted, enter:
- **Subscription ID**: From Step 1
- **Resource Group**: From Step 1
- **Storage Account**: From Step 1

### Step 4: Enable SFTP (30 seconds)

1. Select option **1** (Enable SFTP)
2. Wait for confirmation

### Step 5: Create User (30 seconds)

1. Select option **2** (Create Container and Local User)
2. Container name: `quickstart`
3. User name: `testuser`
4. **Save the password immediately!**

### Step 6: Test SFTP Connection (30 seconds)

```bash
# Replace with your actual values
sftp testuser.YOUR_STORAGE_ACCOUNT@YOUR_STORAGE_ACCOUNT.blob.core.windows.net

# At the sftp> prompt:
put myfile.txt
ls
bye
```

## 🎉 Success!

You've successfully:
- ✅ Created an Azure Storage account with HNS
- ✅ Enabled SFTP support
- ✅ Created a container and SFTP user
- ✅ Transferred files via SFTP

---

## 🧹 Cleanup (Save Costs)

### Disable SFTP (keeps data, stops hourly charges)
```bash
az storage account update \
  --name $STORAGE_ACCOUNT \
  --resource-group $RESOURCE_GROUP \
  --enable-sftp false
```

### Delete Everything (removes all resources)
```bash
az group delete --name $RESOURCE_GROUP --yes --no-wait
```

---

## 📖 Next Steps

Now that you have the basics working:

1. **Read the full README.md** for detailed explanations
2. **Try the learning exercises** to deepen understanding
3. **Experiment with permissions** (read-only users, multiple containers)
4. **Test SSH key authentication** instead of passwords

---

## 🆘 Quick Troubleshooting

### "Authentication failed"
```bash
az login
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

### "Container name invalid"
- Use lowercase only
- 3-63 characters
- Letters, numbers, hyphens

### "SFTP connection refused"
- Verify SFTP is enabled: `az storage account show -n $STORAGE_ACCOUNT -g $RESOURCE_GROUP --query isSftpEnabled`
- Check username format: `username.storageaccount@storageaccount.blob.core.windows.net`

---

**Need more help? Check the full README.md!**
