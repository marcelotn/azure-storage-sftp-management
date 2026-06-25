# Delete Operations Feature Guide

## Overview

The Azure Storage SFTP Management Tool now includes **deletion capabilities** for both local users and containers. This guide explains how to safely use these features.

---

## ⚠️ IMPORTANT WARNINGS

### Local User Deletion
- **Immediately revokes SFTP access** - The user can no longer connect
- **Cannot be undone** - The user must be recreated if needed
- **Permissions are lost** - All container access permissions are permanently removed

### Container Deletion
- **PERMANENTLY DELETES ALL DATA** - All blobs in the container are deleted
- **CANNOT BE UNDONE** - No recovery without backups
- **Breaks user access** - Users with permissions to this container can no longer access it

---

## Features Added

### Option 5: Delete Local User

Permanently removes a local SFTP user from the storage account.

**When to use:**
- Revoking SFTP access for a user
- Cleaning up unused user accounts
- Security incident requiring immediate access revocation
- User no longer needs access to the storage account

**What happens:**
1. User is immediately removed from the storage account
2. All SFTP connections for that user are rejected
3. All permission scopes for the user are deleted
4. The user cannot be recovered (must be recreated)

### Option 6: Delete Container

Permanently deletes a blob container and all its contents.

**When to use:**
- Removing test/development containers
- Cleaning up unused storage
- Decommissioning projects
- Freeing up storage space

**What happens:**
1. All blobs in the container are permanently deleted
2. The container itself is removed
3. Users with permissions to this container lose access
4. Data cannot be recovered without backups

---

## How to Use

### Deleting a Local User

#### Step 1: List existing users (recommended)

```
Select option 3 to see all current users before deleting
```

#### Step 2: Select delete option

```
Select option: 5
```

#### Step 3: Enter username

```
Local user name to delete: testuser
```

#### Step 4: Confirm deletion

```
⚠️  WARNING: This will permanently delete the user and revoke all SFTP access!
   The user will no longer be able to connect via SFTP.
   Are you sure you want to delete this user? (y/N): y
```

#### Step 5: Review results

```
✅ Local user deleted successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
👤 Deleted User: testuser
📁 Home Directory: testcontainer
🔒 Permissions Removed: 1 scope(s)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The user can no longer access SFTP.
   All SFTP connections with this username will be rejected.
```

---

### Deleting a Container

#### Step 1: List existing containers (recommended)

```
Select option 3 to see all current containers before deleting
```

#### Step 2: Select delete option

```
Select option: 6
```

#### Step 3: Enter container name

```
Container name to delete: testcontainer
```

#### Step 4: Type container name to confirm

```
⚠️  DANGER: This will PERMANENTLY DELETE the container and ALL its data!
   • All blobs in the container will be deleted
   • This action CANNOT be undone
   • Any backups or snapshots must be managed separately

   Type the container name 'testcontainer' to confirm: testcontainer
```

**Important:** You must type the exact container name to confirm. This prevents accidental deletions.

#### Step 5: Review results

```
✅ Container deleted successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
📦 Deleted Container: testcontainer
📊 Had Data: Yes (all blobs deleted)
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The container and ALL its contents have been permanently deleted.
   Any users with permissions to this container can no longer access it.

💡 Tip: Remember to delete or update local users that had permissions to this container.
```

---

## Complete Workflow Examples

### Example 1: Clean Up Test Environment

**Scenario:** You created test users and containers, now you want to clean them up.

**Steps:**

1. **List everything first** (Option 3)
   ```
   Containers: testcontainer, demo-container
   Users: testuser, demo-user
   ```

2. **Delete users first** (Option 5)
   ```
   Delete user: testuser → Confirmed
   Delete user: demo-user → Confirmed
   ```

3. **Then delete containers** (Option 6)
   ```
   Delete container: testcontainer → Confirmed
   Delete container: demo-container → Confirmed
   ```

**Result:** Clean storage account with no test resources.

---

### Example 2: Revoke User Access Immediately

**Scenario:** A user's credentials may have been compromised.

**Steps:**

1. **Delete the user immediately** (Option 5)
   ```
   Delete user: compromised-user → Confirmed
   ```

2. **Verify deletion** (Option 3)
   ```
   User no longer appears in the list
   ```

3. **Recreate user with new credentials** (Option 2)
   ```
   Create new user: new-secure-user
   Password: [new secure password]
   ```

**Result:** Old credentials are invalid, new secure access established.

---

### Example 3: Project Decommissioning

**Scenario:** A project is ending and you need to remove all related resources.

**Steps:**

1. **List all resources** (Option 3)
   ```
   Identify project-specific containers and users
   ```

2. **Backup data first** (outside this tool)
   ```
   Use az storage blob download-batch or Azure Portal
   ```

3. **Delete users** (Option 5)
   ```
   Remove all project users
   ```

4. **Delete containers** (Option 6)
   ```
   Remove all project containers
   ```

**Result:** Project resources removed, storage costs reduced.

---

## Safety Features

### User Deletion Safeguards

1. **Existence check** - Verifies user exists before attempting deletion
2. **Confirmation prompt** - Requires explicit "y" or "yes" to proceed
3. **Detailed summary** - Shows what was deleted after confirmation
4. **Clear warnings** - Explains consequences before deletion

### Container Deletion Safeguards

1. **Existence check** - Verifies container exists before attempting deletion
2. **Name confirmation** - Must type exact container name to proceed
3. **Multiple warnings** - Clearly states data will be permanently lost
4. **Data detection** - Reports whether container had blobs
5. **User reminder** - Suggests cleaning up users with permissions to deleted container

---

## Error Handling

### Common Errors and Solutions

#### User Does Not Exist

```
❌ Local user 'nonexistent' does not exist.
   Use option 3 to list all existing users.
```

**Solution:** Use Option 3 to see available users, then try again.

---

#### Container Does Not Exist

```
❌ Container 'nonexistent' does not exist.
   Use option 3 to list all existing containers.
```

**Solution:** Use Option 3 to see available containers, then try again.

---

#### Container Has Active Lease

```
❌ Azure Request Failed: The container has an active lease
   Error Code: LeaseIdMissing
   The container has an active lease. Break the lease first before deleting.
```

**Solution:** Break the lease using Azure CLI:
```bash
az storage container lease break --container-name mycontainer --account-name mystorageaccount
```

---

#### Insufficient Permissions

```
❌ Azure Request Failed: Authorization failed
   Error Code: AuthorizationPermissionMismatch
```

**Solution:** Ensure you have the correct Azure RBAC role:
- **Storage Account Contributor** (for management operations)
- **Storage Blob Data Contributor** (for container operations)

---

## Best Practices

### Before Deleting Users

✅ **DO:**
- List all users first (Option 3)
- Document which users have access to which containers
- Verify the user is no longer needed
- Consider regenerating password (Option 4) instead if just resetting credentials

❌ **DON'T:**
- Delete users without checking their permissions first
- Delete users while they may be actively using SFTP
- Delete users without notifying the user's owner

---

### Before Deleting Containers

✅ **DO:**
- **BACKUP DATA FIRST** - Download all important files
- List all containers first (Option 3)
- Check if container has data (shown after deletion attempt)
- Delete associated users first (Option 5)
- Verify no production data exists in the container
- Document what was deleted and when

❌ **DON'T:**
- Delete containers without backing up data
- Delete containers without checking for important blobs
- Delete production containers without team approval
- Rush through the confirmation prompts

---

### After Deletion

✅ **DO:**
- Verify deletion with Option 3
- Update documentation to reflect removed resources
- Notify team members about deleted resources
- Monitor Azure costs to confirm reduction

---

## Azure CLI Equivalents

If you prefer using Azure CLI, here are the equivalent commands:

### Delete Local User

```bash
az storage account local-user delete \
  --account-name tokonstechsample \
  --resource-group rg-sample-nstech \
  --username testuser
```

### Delete Container

```bash
az storage container delete \
  --account-name tokonstechsample \
  --name testcontainer \
  --auth-mode login
```

### List Users

```bash
az storage account local-user list \
  --account-name tokonstechsample \
  --resource-group rg-sample-nstech
```

### List Containers

```bash
az storage container list \
  --account-name tokonstechsample \
  --auth-mode login
```

---

## Technical Details

### User Deletion Process

1. Validates user name format (3-64 characters)
2. Retrieves storage account resource
3. Gets local user collection
4. Checks if user exists
5. Retrieves user details (for display)
6. Calls `DeleteAsync(WaitUntil.Completed)`
7. Displays confirmation with details

**SDK Used:** `Azure.ResourceManager.Storage`  
**Operation:** Management plane (ARM API)

---

### Container Deletion Process

1. Validates container name format (3-63 characters, lowercase)
2. Creates `BlobServiceClient` for data plane access
3. Gets container client
4. Checks if container exists
5. Retrieves container properties
6. Checks for blobs (limited scan for quick feedback)
7. Calls `DeleteAsync()`
8. Displays confirmation with details

**SDK Used:** `Azure.Storage.Blobs`  
**Operation:** Data plane (Blob Storage API)

---

## Updated Menu Structure

```
╔═══════════════════════════════════════════════════════════════╗
║                        MAIN MENU                              ║
╠═══════════════════════════════════════════════════════════════╣
║  1. Enable SFTP on Storage Account                           ║
║  2. Create Container and Local User                          ║
║  3. List All Containers and Local Users                      ║
║  4. Regenerate Password for Existing User                    ║
║  5. Delete Local User                          [NEW]         ║
║  6. Delete Container                           [NEW]         ║
║  7. Exit                                                     ║
╚═══════════════════════════════════════════════════════════════╝
```

---

## Security Considerations

### User Deletion

- ✅ Immediately revokes access (no delay)
- ✅ Cannot be bypassed or recovered
- ✅ All active SFTP sessions are terminated
- ⚠️ User must be recreated if access needed again

### Container Deletion

- ✅ Permanently removes all data
- ✅ Cannot be recovered without external backups
- ⚠️ No "soft delete" or recycle bin (unless configured separately in Azure)
- ⚠️ Users with permissions lose access but are not automatically cleaned up

---

## Cost Impact

### User Deletion

- **No direct cost impact** - Users don't incur charges
- **Indirect benefit** - Reduces security risk of unused accounts

### Container Deletion

- **Immediate storage cost reduction** - Freed storage is no longer billed
- **Reduced SFTP costs** - If all containers and users are deleted, consider disabling SFTP
- **Transaction cost** - Deletion operation has minimal transaction cost

---

## Summary

**New Features:**
- ✅ Delete local SFTP users (Option 5)
- ✅ Delete blob containers (Option 6)

**Safety Features:**
- ⚠️ Explicit confirmation prompts
- ⚠️ Container name re-typing requirement
- ⚠️ Clear warnings about permanent deletion
- ⚠️ Existence checks before deletion

**Best Practice:**
1. Always list resources first (Option 3)
2. Backup data before deleting containers
3. Delete users before deleting their containers
4. Document what was deleted and why

**Remember:**
- **User deletion = Immediate SFTP access revocation**
- **Container deletion = Permanent data loss**
- **Both operations cannot be undone!**

---

**Ready to use! Use with caution! 🔐**
