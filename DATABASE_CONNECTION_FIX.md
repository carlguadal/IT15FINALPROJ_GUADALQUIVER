# Database Connection Error Fix

## Issue Description
The application was trying to connect to a remote database server (`db50204.databaseasp.net`) that is not accessible, causing a SQL Server connection error when trying to login.

## Error Message
```
SqlException: A network-related or instance-specific error occurred while establishing a connection to SQL Server. 
The server was not found or was not accessible.
```

## Root Cause
The connection string in `appsettings.json` was pointing to the wrong SQL Server instance.

## Solution Applied
Updated the connection string to point to your local SQL Server instance:

### Old Connection String (WRONG):
```json
"Server=db50204.databaseasp.net; Database=db50204; User Id=db50204; Password=R=s23G?h-yW6;..."
```

### New Connection String (CORRECT):
```json
"Server=EUAN\\SQLEXPRESS;Database=IT15_FINALPROJ;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
```

## Connection String Breakdown
- **Server**: `EUAN\SQLEXPRESS` - Your local SQL Server Express instance
- **Database**: `IT15_FINALPROJ` - Your project database name
- **Integrated Security**: `True` - Uses Windows Authentication (no username/password needed)
- **TrustServerCertificate**: `True` - Trusts the SQL Server certificate
- **MultipleActiveResultSets**: `True` - Allows multiple queries on the same connection

## Files Modified
- `IT15_FinalProj/appsettings.json` - Updated DefaultConnection string

## Before Running the Application

### 1. Verify SQL Server is Running
Open **SQL Server Configuration Manager** or **Services** and ensure:
- **SQL Server (SQLEXPRESS)** service is running
- If not running, start the service

### 2. Verify Database Exists
Open **SQL Server Management Studio (SSMS)** and:
1. Connect to `EUAN\SQLEXPRESS`
2. Check if database `IT15_FINALPROJ` exists
3. If it doesn't exist, run the SQL script: `IT15_FINALPROJ_Database_SSMS.sql`

### 3. Verify Windows Authentication
Ensure your Windows user account has access to SQL Server:
1. In SSMS, expand **Security** > **Logins**
2. Your Windows account should be listed
3. If not, add it with appropriate permissions

## Alternative: If Database Doesn't Exist

If you haven't created the database yet, you have two options:

### Option 1: Run the SQL Script
```bash
# In SSMS, open and execute:
IT15_FINALPROJ_Database_SSMS.sql
```

### Option 2: Use Entity Framework Migrations
```bash
# In the project directory, run:
cd IT15_FinalProj
dotnet ef database update
```

## Testing the Connection

After fixing the connection string:

1. **Stop the application** if it's running (Ctrl+C in terminal or Stop in Visual Studio)
2. **Restart the application**
3. **Navigate to the login page**
4. **Try logging in with**:
   - Username: `admin`
   - Password: `Admin@123`

## Troubleshooting

### If you still get connection errors:

#### Error: "Login failed for user"
- Your Windows account doesn't have SQL Server access
- Solution: Add your Windows account to SQL Server logins in SSMS

#### Error: "Cannot open database IT15_FINALPROJ"
- Database doesn't exist
- Solution: Run the SQL script or EF migrations

#### Error: "SQL Server does not exist or access denied"
- SQL Server service is not running
- Solution: Start SQL Server (SQLEXPRESS) service

#### Error: "Named Pipes Provider error"
- SQL Server is not configured for Named Pipes
- Solution: Enable Named Pipes in SQL Server Configuration Manager

### How to Enable Named Pipes:
1. Open **SQL Server Configuration Manager**
2. Expand **SQL Server Network Configuration**
3. Click **Protocols for SQLEXPRESS**
4. Right-click **Named Pipes** > **Enable**
5. Right-click **TCP/IP** > **Enable**
6. Restart **SQL Server (SQLEXPRESS)** service

## Quick Verification Commands

### Check if SQL Server is running (PowerShell):
```powershell
Get-Service | Where-Object {$_.Name -like "*SQL*"}
```

### Check if database exists (in SSMS):
```sql
SELECT name FROM sys.databases WHERE name = 'IT15_FINALPROJ'
```

## Status
✅ **FIXED** - Connection string updated to point to local SQL Server instance.

## Next Steps
1. Ensure SQL Server (SQLEXPRESS) service is running
2. Verify database IT15_FINALPROJ exists
3. Restart the application
4. Test login with admin/Admin@123

## Date Fixed
April 30, 2026
