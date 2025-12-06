# 🗳️ Smart Voting System - Setup Guide

## Easy Step-by-Step Guide for Windows

---

## ✅ Before You Start

Make sure you have these installed on your computer:

1. **Visual Studio 2022** (or Visual Studio Code)
2. **SQL Server Express** (free version)
3. **.NET 8 SDK**

---

## 🚀 Step-by-Step Setup

### Step 1: Open Terminal (Command Prompt or PowerShell)

Press `Windows + R`, type `cmd` and press Enter.

Or search for "PowerShell" in the Start menu.

---

### Step 2: Navigate to Your Project Folder

```bash
cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"
```

---

### Step 3: Check if .NET is Installed

```bash
dotnet --version
```

You should see something like `8.0.xxx`. If not, download .NET 8 from: https://dotnet.microsoft.com/download

---

### Step 4: Restore Project Packages

```bash
dotnet restore
```

Wait for it to finish. You should see "Restore completed".

---

### Step 5: Check Database Connection

Open the file `appsettings.json` and check the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EVotingSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

**Note:** If your SQL Server has a different name, change `localhost\\SQLEXPRESS` to your server name.

---

### Step 6: Make Sure SQL Server is Running

Open a new terminal and run:

```bash
net start MSSQL$SQLEXPRESS
```

If it says "already started", that's good! ✅

---

### Step 7: Create the Database (First Time Only)

```bash
dotnet ef database update
```

This will create all the tables automatically.

**If you get an error about Entity Framework, run this first:**

```bash
dotnet tool install --global dotnet-ef
```

Then try Step 7 again.

---

### Step 8: Run the Project

```bash
dotnet run
```

Wait for the message:
```
Now listening on: http://localhost:5000
```

---

### Step 9: Open the Website

Open your web browser (Chrome, Edge, Firefox) and go to:

```
http://localhost:5000
```

---

## 🔐 Login Credentials

### Admin Login
- **URL:** http://localhost:5000/Admin/Login
- **Username:** `admin`
- **Password:** `Admin@123`

### Student Login
- **URL:** http://localhost:5000/Account/Login
- Register a new student account or use an existing one

---

## 🛑 How to Stop the Project

Press `Ctrl + C` in the terminal where the project is running.

---

## 🔄 How to Run Again Next Time

1. Open Terminal
2. Navigate to project folder:
   ```bash
   cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"
   ```
3. Run the project:
   ```bash
   dotnet run
   ```
4. Open browser: http://localhost:5000

---

## ❌ Common Problems & Solutions

### Problem: "SQL Server not found"
**Solution:** Make sure SQL Server Express is installed and running:
```bash
net start MSSQL$SQLEXPRESS
```

### Problem: "Port 5000 already in use"
**Solution:** Change the port in `Properties/launchSettings.json` or kill the process using that port.

### Problem: "dotnet not recognized"
**Solution:** Install .NET 8 SDK from https://dotnet.microsoft.com/download

### Problem: "Cannot connect to database"
**Solution:** 
1. Open SQL Server Management Studio (SSMS)
2. Connect to `localhost\SQLEXPRESS`
3. Make sure you can see the `EVotingSystem` database

---

## 📱 Quick Commands Reference

| Action | Command |
|--------|---------|
| Go to project folder | `cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"` |
| Restore packages | `dotnet restore` |
| Update database | `dotnet ef database update` |
| Run project | `dotnet run` |
| Stop project | `Ctrl + C` |
| Check .NET version | `dotnet --version` |
| Start SQL Server | `net start MSSQL$SQLEXPRESS` |

---

## ✨ You're Done!

Your Smart Voting System should now be running! 🎉

- Admin Dashboard: http://localhost:5000/Admin/Dashboard
- Student Dashboard: http://localhost:5000/Student/Dashboard
- Home Page: http://localhost:5000

---

**Need Help?** Check the error message carefully and look at the Common Problems section above.

