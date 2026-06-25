# Password Regeneration Guide

## Overview

The **Regenerate Password** feature allows you to generate a new password for an existing SFTP local user without needing to recreate the user or modify their permissions.

---

## When to Use Password Regeneration

### Common Scenarios

1. **Lost or Forgotten Password**
   - You or a user lost the original password
   - Password was not saved properly when first created

2. **Security Breach**
   - Password was accidentally shared
   - Suspected unauthorized access
   - Password may have been compromised

3. **Regular Password Rotation**
   - Compliance requirements (e.g., change password every 90 days)
   - Security best practice
   - Organizational policy

4. **Revoke Access**
   - Need to immediately invalidate a shared password
   - Remove access temporarily without deleting the user
   - Change access after employee/contractor departure

---

## How to Regenerate a Password

### Step 1: List Existing Users (Optional but Recommended)

Before regenerating, verify the user exists:

1. Run the application: `dotnet run`
2. Select **Option 3: List All Containers and Local Users**
3. Note the username you want to regenerate

Example output:
```
👥 LOCAL USERS:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
   👤 sftpuser01
	  Home Directory: /my-data-container
	  Authentication: Password
	  Permissions:
		 • Container: my-data-container
		   Access: Read, Write, Delete, List, Create
```

### Step 2: Regenerate Password

1. Select **Option 4: Regenerate Password for Existing User**
2. Enter the username (e.g., `sftpuser01`)
3. Confirm the operation when prompted

**Interactive Example:**
```
🔄 Regenerate Password for Existing User
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
💡 Tip: Use option 3 to list all existing users first.

   Local user name: sftpuser01

⚠️  Warning: The old password will be invalidated immediately.
   Continue? (y/N): y

🔄 Regenerating password for local user 'sftpuser01'...
🔄 Generating new secure password...

✅ Password regenerated successfully!
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
👤 Username: sftpuser01
🔑 New Password: Abc123NewPassword...32CharPassword...
🌐 SFTP Host: mystoragesftp001.blob.core.windows.net
📁 Home Directory: /my-data-container
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

⚠️  IMPORTANT: The old password is now invalid!
   Save this new password securely. You cannot retrieve it later.

📌 SFTP Connection Example:
   sftp sftpuser01.mystoragesftp001@mystoragesftp001.blob.core.windows.net
```

### Step 3: Save the New Password

**Critical:** The new password is displayed only once and cannot be retrieved later.

- Copy the password immediately
- Store it in a secure password manager
- Update any applications or scripts using the old password
- Provide the new password to authorized users

### Step 4: Test the Connection

Verify the new password works:

```bash
sftp sftpuser01.mystoragesftp001@mystoragesftp001.blob.core.windows.net
# Enter the NEW password when prompted
```

---

## Important Notes

### What Happens During Regeneration

1. ✅ **New password generated** - Azure creates a new secure 32+ character password
2. ❌ **Old password invalidated** - The previous password stops working immediately
3. ⚠️ **Active connections** - Existing SFTP sessions may be disconnected
4. ✅ **Permissions unchanged** - User's access rights remain the same
5. ✅ **Home directory unchanged** - User's home directory stays the same
6. ✅ **SSH keys unaffected** - Any SSH keys remain valid

### What Does NOT Change

- Username
- Container permissions (rwdlc)
- Home directory
- SSH keys (if configured)
- User's SID (Security Identifier)
- Any other user properties

### Error Cases

#### User Does Not Exist
```
❌ Local user 'nonexistentuser' does not exist.
   Use option 3 to list all existing users.
```
**Solution:** Use Option 3 to see valid usernames

#### User Has No Password Authentication
```
❌ Local user 'sshkeyuser' does not have password authentication enabled.
   This user may only use SSH key authentication.
```
**Solution:** This user was created with SSH key authentication only and cannot use passwords

#### Azure Request Failed
```
❌ Azure Request Failed: [error message]
   Error Code: [error code]
```
**Solution:** Check Azure permissions, network connectivity, and storage account status

---

## Best Practices

### Security

1. **Change passwords immediately** if:
   - Password was shared via insecure channel (email, chat)
   - Suspicious activity detected
   - Employee/contractor leaves

2. **Use password rotation schedule**:
   - Every 90 days for compliance
   - After security incidents
   - When team members change

3. **Prefer SSH keys** over passwords:
   - More secure
   - No need to regenerate periodically
   - Cannot be "forgotten"

### Operations

1. **List users first** (Option 3):
   - Verify username spelling
   - Check current permissions
   - Confirm authentication method

2. **Notify users before regenerating**:
   - If password is shared with others
   - To minimize connection disruptions
   - To coordinate password updates

3. **Test after regeneration**:
   - Verify new password works
   - Update automated scripts/apps
   - Document in password manager

4. **Keep audit trail**:
   - Note when passwords were regenerated
   - Document reason for regeneration
   - Track who has access

---

## Comparison: Regenerate vs Recreate User

| Action | Regenerate Password | Delete & Recreate User |
|--------|---------------------|------------------------|
| **Username** | Stays same | Must create new name or wait |
| **Permissions** | Unchanged | Must reconfigure |
| **Home Directory** | Unchanged | Must reconfigure |
| **SSH Keys** | Unchanged | Lost (must re-add) |
| **User SID** | Unchanged | New SID |
| **Time Required** | < 1 minute | 2-3 minutes |
| **Risk** | Low | Medium (misconfiguration) |
| **When to Use** | Password issue only | Need to change permissions too |

**Recommendation:** Use **Regenerate Password** when only the password needs to change.

---

## Azure CLI Alternative

You can also regenerate passwords using Azure CLI:

```bash
# Regenerate password for a local user
az storage account local-user regenerate-password \
  --account-name mystoragesftp001 \
  --resource-group my-resource-group \
  --name sftpuser01

# Output example:
# {
#   "sshPassword": "Abc123NewPassword...32CharPassword..."
# }
```

---

## Troubleshooting

### Password Not Working After Regeneration

**Symptoms:**
- SFTP connection refused
- "Authentication failed" error

**Checklist:**
1. ✅ Did you copy the complete password? (32+ characters)
2. ✅ Are you using the NEW password, not the old one?
3. ✅ Is the username format correct? `username.storageaccount@storageaccount.blob.core.windows.net`
4. ✅ Is SFTP still enabled on the storage account?

### Old Password Still Works

**This should not happen.** If the old password still works after regeneration:
1. Wait 30 seconds and try again (propagation delay)
2. Verify you regenerated the correct user
3. Check Azure Portal to see if regeneration completed
4. Contact Azure Support if issue persists

### Cannot Regenerate for SSH Key User

**Symptoms:**
```
❌ Local user 'username' does not have password authentication enabled.
```

**Explanation:**
- User was created with SSH keys only
- Azure local users can use passwords OR SSH keys OR both
- This user has SSH keys but no password

**Solutions:**
1. Use SSH key authentication instead
2. Recreate user with password enabled
3. Add password authentication to existing user (advanced, see Azure CLI)

---

## Code Example: Programmatic Usage

If you want to integrate password regeneration into your own application:

```csharp
using Azure.Identity;
using ConsoleApp1;

// Setup
var credential = new DefaultAzureCredential();
var manager = new AzureStorageSftpManager(
	subscriptionId: "your-subscription-id",
	resourceGroupName: "your-resource-group",
	storageAccountName: "your-storage-account",
	credential: credential
);

// Regenerate password
var newPassword = await manager.RegenerateLocalUserPasswordAsync("sftpuser01");

if (newPassword != null)
{
	Console.WriteLine($"New password: {newPassword}");
	// Store in secure location
	// Update configuration
	// Notify users
}
else
{
	Console.WriteLine("Password regeneration failed");
	// Handle error
}
```

---

## FAQ

### Q: Can I specify my own password?
**A:** No. Azure generates secure passwords automatically. You cannot set custom passwords.

### Q: How long is the generated password?
**A:** Minimum 32 characters, automatically generated by Azure with high entropy.

### Q: Does regeneration affect SSH keys?
**A:** No. SSH keys remain valid and unchanged.

### Q: Can I regenerate without confirmation?
**A:** The application requires confirmation to prevent accidental regeneration. You can modify the code to skip this.

### Q: How quickly does the new password take effect?
**A:** Immediately. The old password is invalidated within seconds.

### Q: Can I revert to the old password?
**A:** No. Once regenerated, the old password is permanently invalid.

### Q: Is there a limit on how often I can regenerate?
**A:** No Azure-imposed limit, but avoid excessive regeneration for operational stability.

### Q: Will active SFTP sessions be disconnected?
**A:** Possibly. Active sessions using the old password may be terminated.

---

## Related Documentation

- **README.md** - Complete application documentation
- **QUICKSTART.md** - Quick setup guide
- **CHEATSHEET.md** - Quick reference commands
- **ARCHITECTURE.md** - Technical implementation details

---

**Security Reminder:** Always treat passwords as sensitive secrets. Never share passwords via insecure channels, commit them to source control, or store them in plain text.
