# Security Remediation Guide

## Issue
GitGuardian detected a hardcoded ConvertTo-SecureString password (`Wallie!dev`) in commit `91a0638`.

## What I Fixed
✅ Removed hardcoded passwords from:
- [recreate-cert.bat](recreate-cert.bat)
- [scripts/build-all.ps1](scripts/build-all.ps1#L24)
- [BUILD-MSIX.md](BUILD-MSIX.md#L72)

All scripts now use the `WALLIE_CERT_PASSWORD` environment variable instead.

## Action Required

### 1. Set the Environment Variable
Choose a **new, secure password** (different from `Wallie!dev`):

**PowerShell (Current Session):**
```powershell
$env:WALLIE_CERT_PASSWORD = "YourNewSecurePassword"
```

**PowerShell (Permanent - User Level):**
```powershell
[System.Environment]::SetEnvironmentVariable('WALLIE_CERT_PASSWORD', 'YourNewSecurePassword', 'User')
```

**Windows GUI:**
1. Search for "Environment Variables" in Windows
2. Click "Edit environment variables for your account"
3. Add new variable: `WALLIE_CERT_PASSWORD` = `YourNewSecurePassword`

### 2. Regenerate Certificate
```batch
# Delete old certificate
del Wallie.pfx
del Wallie.cer

# Create new certificate with new password
.\recreate-cert.bat
```

### 3. Clean Git History (CRITICAL)
The exposed password is still in your git history. You have two options:

**Option A: Use BFG Repo Cleaner (Recommended)**
```powershell
# Download BFG from https://rtyley.github.io/bfg-repo-cleaner/
java -jar bfg.jar --replace-text passwords.txt
git reflog expire --expire=now --all
git gc --prune=now --aggressive
git push --force
```

Create `passwords.txt` with:
```
Wallie!dev==>***REMOVED***
```

**Option B: Filter Branch (Manual)**
```powershell
git filter-branch --force --index-filter `
  "git rm --cached --ignore-unmatch recreate-cert.bat scripts/build-all.ps1" `
  --prune-empty --tag-name-filter cat -- --all

git push --force --all
```

### 4. Verify Repository is Clean
```powershell
# Search for any remaining secrets
git log -p | Select-String "Wallie!dev"
```

If nothing is found, you're good!

### 5. Rotate Any Production Credentials
If `Wallie!dev` was used anywhere else (other projects, servers, etc.), change those passwords immediately.

## Prevention
- ✅ Passwords now use environment variables
- Consider adding `.env` files to `.gitignore` for local secrets
- Use a secrets management tool (Azure Key Vault, AWS Secrets Manager, etc.)
- Enable GitGuardian or git-secrets pre-commit hooks

## Need Help?
Contact your security team if you're unsure about any step.
