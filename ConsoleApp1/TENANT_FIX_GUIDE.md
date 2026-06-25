# Multi-Tenant Authentication Fix Guide

## ✅ The Issue Has Been Fixed!

Your error was caused by **multi-tenant authentication** - you're logged in to the wrong Azure AD tenant.

---

## What Was the Error?

```
❌ Authentication failed: The access token is from the wrong issuer
'https://sts.windows.net/72f988bf-86f1-41af-91ab-2d7cd011db47/'
It must match the tenant 'https://sts.windows.net/12efbf12-e93f-4d5c-af82-5996ad28ba1b/'
```

**Translation:**
- Your token is from: **Microsoft tenant** (`72f988bf...`)
- Your subscription needs: **Your company tenant** (`12efbf12...`)

This happens when:
- You have accounts in multiple tenants (e.g., work + Microsoft account)
- Visual Studio is caching a token from the wrong tenant
- Azure CLI is authenticated to a different tenant than your subscription

---

## Solution 1: Use Tenant ID (RECOMMENDED - Already Fixed!)

The application now asks for an optional Tenant ID. Here's how to use it:

### Step 1: Get Your Tenant ID

```powershell
# Get tenant ID from your subscription
az account show --query tenantId --output tsv
```

**Your Tenant ID:** `12efbf12-e93f-4d5c-af82-5996ad28ba1b`

### Step 2: Run the Application

```powershell
cd C:\Projects\SFTP-Management\ConsoleApp1
dotnet run
```

### Step 3: Provide Details INCLUDING Tenant ID

```
Subscription ID: 61d228e0-9342-4378-ba43-21737cf8e4fd
Resource Group Name: rg-sample-nstech
Storage Account Name: tokonstechsample
Tenant ID (optional, press Enter to skip): 12efbf12-e93f-4d5c-af82-5996ad28ba1b
```

**That's it!** The application will now use the correct tenant.

---

## Solution 2: Fix Azure CLI Authentication

If you want to fix the underlying issue:

### Option A: Login with Specific Tenant

```powershell
# Logout
az logout

# Login to specific tenant
az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b

# Verify
az account show
```

### Option B: Set Default Tenant for Subscription

```powershell
# After logging in
az account set --subscription 61d228e0-9342-4378-ba43-21737cf8e4fd

# Verify
az account show
```

---

## Solution 3: Fix Visual Studio Authentication

If Visual Studio is caching the wrong tenant:

### Step 1: Sign Out of Visual Studio

1. Open Visual Studio 2026
2. Go to **Tools** → **Options**
3. Navigate to **Azure Service Authentication**
4. Click **Account Selection**
5. **Sign out** of all accounts

### Step 2: Sign In to Correct Tenant

1. Click **Add an account**
2. Sign in with: `marcelo_n@yahoo.com`
3. When prompted, select the **Toko Informatica Ltda** tenant
4. Verify the correct subscription is shown

### Step 3: Set as Default

1. Make sure your subscription is selected as default
2. Click **OK** to save

---

## How to Know Which Solution to Use

### Use Solution 1 (Tenant ID in App) - ✅ EASIEST
- **When:** You want a quick fix without changing system authentication
- **Pros:** Works immediately, no system changes needed
- **Cons:** Must enter tenant ID each time

### Use Solution 2 (Fix Azure CLI)
- **When:** You primarily use Azure CLI
- **Pros:** Fixes CLI permanently, other tools work too
- **Cons:** Requires re-login

### Use Solution 3 (Fix Visual Studio)
- **When:** You use Visual Studio extensively
- **Pros:** Fixes Visual Studio integration
- **Cons:** Only affects Visual Studio

**RECOMMENDED:** Use **Solution 1** (already implemented!) + **Solution 2** for best results.

---

## Quick Reference

### Your Azure Details
```
Subscription ID: 61d228e0-9342-4378-ba43-21737cf8e4fd
Subscription Name: Visual Studio Enterprise Subscription
Tenant ID: 12efbf12-e93f-4d5c-af82-5996ad28ba1b
Tenant Name: Toko Informatica Ltda
Resource Group: rg-sample-nstech
Storage Account: tokonstechsample
```

### One-Command Fix

```powershell
# Re-login to correct tenant
az logout
az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b
az account set --subscription 61d228e0-9342-4378-ba43-21737cf8e4fd
```

### Run Application with Tenant ID

```powershell
cd C:\Projects\SFTP-Management\ConsoleApp1
dotnet run

# When prompted:
# Subscription ID: 61d228e0-9342-4378-ba43-21737cf8e4fd
# Resource Group: rg-sample-nstech
# Storage Account: tokonstechsample
# Tenant ID: 12efbf12-e93f-4d5c-af82-5996ad28ba1b
```

---

## Understanding Multi-Tenant Scenarios

### What Are Tenants?

A **tenant** is an Azure AD organization. You can have access to multiple tenants:

**Example:**
- **Personal Microsoft Account** → Microsoft tenant (`72f988bf...`)
- **Work Account** → Company tenant (`12efbf12...`)
- **Partner Account** → Partner tenant (`xxxxxxxx...`)

### How Authentication Works

When you use `DefaultAzureCredential`, it tries multiple methods:

1. **Environment Variables** → No tenant preference
2. **Managed Identity** → Uses VM tenant
3. **Visual Studio** → Uses cached token (may be wrong tenant!)
4. **Azure CLI** → Uses `az login` tenant
5. **Azure PowerShell** → Uses `Connect-AzAccount` tenant

**The Problem:** If Visual Studio cached a token from the Microsoft tenant, it uses that even though your subscription is in your company tenant.

**The Fix:** Specify the tenant ID explicitly so the credential knows which tenant to use.

---

## Verification Steps

After applying any solution, verify it works:

### Step 1: Check Authentication
```powershell
az account show
```

**Expected Output:**
```json
{
  "id": "61d228e0-9342-4378-ba43-21737cf8e4fd",
  "tenantId": "12efbf12-e93f-4d5c-af82-5996ad28ba1b",
  "name": "Visual Studio Enterprise Subscription"
}
```

✅ **Check:** `tenantId` matches `12efbf12-e93f-4d5c-af82-5996ad28ba1b`

### Step 2: Test Storage Account Access
```powershell
az storage account show \
  --name tokonstechsample \
  --resource-group rg-sample-nstech
```

**Expected:** Account details displayed (no error)

### Step 3: Run Application
```powershell
cd C:\Projects\SFTP-Management\ConsoleApp1
dotnet run
```

**Expected Output:**
```
✅ Credential created successfully
🔐 Testing Azure authentication...
✅ Successfully authenticated to subscription: Visual Studio Enterprise Subscription

[Main Menu appears]
```

---

## Common Questions

### Q: Why do I have two tenants?

**A:** Common scenarios:
- You use a **personal Microsoft account** (outlook.com, hotmail.com, etc.) → Microsoft tenant
- You have a **work/company account** → Company tenant
- You're a **guest** in another organization → Multiple tenants

### Q: How do I know which tenant to use?

**A:** Use the tenant associated with your subscription:

```powershell
az account show --query tenantId --output tsv
```

### Q: Will this affect other Azure tools?

**A:** 
- Specifying tenant in the app: ❌ No impact on other tools
- Fixing Azure CLI (`az login --tenant`): ✅ Affects Azure CLI only
- Fixing Visual Studio: ✅ Affects Visual Studio only

### Q: Can I avoid entering tenant ID every time?

**A:** Yes! Options:
1. Set environment variable:
   ```powershell
   $env:AZURE_TENANT_ID = "12efbf12-e93f-4d5c-af82-5996ad28ba1b"
   dotnet run
   ```

2. Hard-code in app (for your use only):
   - Edit `Program.cs`
   - Set `var tenantId = "12efbf12-e93f-4d5c-af82-5996ad28ba1b";` before credential creation

3. Fix Azure CLI permanently (Solution 2)

---

## Prevention

To avoid this issue in the future:

### 1. Always Login with Tenant
```powershell
az login --tenant YOUR_TENANT_ID
```

### 2. Use Account Selection in Visual Studio
When signing in to Visual Studio:
- Choose the correct account for each tenant
- Set the right subscription as default

### 3. Use Environment Variables for Automation
```powershell
# In your PowerShell profile or script
$env:AZURE_TENANT_ID = "12efbf12-e93f-4d5c-af82-5996ad28ba1b"
```

### 4. Document Your Tenants
Keep a note of which accounts belong to which tenants:
```
Personal: marcelo_n@yahoo.com → Microsoft tenant (72f988bf...)
Work: marcelo_n@yahoo.com → Toko Informatica (12efbf12...)
```

---

## Summary

**Problem:** Multi-tenant authentication causing wrong tenant token

**Solutions (in order of ease):**
1. ✅ **Enter Tenant ID in app** (already implemented!)
2. Fix Azure CLI: `az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b`
3. Fix Visual Studio: Sign out and sign in to correct tenant

**Your Next Steps:**
1. Run: `az logout && az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b`
2. Run: `dotnet run` from ConsoleApp1 folder
3. When prompted, enter your tenant ID: `12efbf12-e93f-4d5c-af82-5996ad28ba1b`

**Result:** Application will work correctly! ✅

---

## Still Having Issues?

If you still get errors after these fixes:

1. **Verify tenant ID:**
   ```powershell
   az account show --query tenantId --output tsv
   ```

2. **Clear credential cache:**
   ```powershell
   # Azure CLI
   az account clear
   az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b

   # Visual Studio - sign out and in
   ```

3. **Try specific credential order:**
   - Close Visual Studio
   - Run `az login --tenant 12efbf12-e93f-4d5c-af82-5996ad28ba1b`
   - Run application with tenant ID

4. **Check error message** - if it's different from the tenant error, refer to **TROUBLESHOOTING.md**

---

**Status: ✅ Fixed - Ready to Use with Tenant ID!**
