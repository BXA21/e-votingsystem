# 🗳️ نظام التصويت الذكي - دليل التشغيل

## دليل سهل خطوة بخطوة لـ Windows

---

## ✅ قبل ما تبدأ

تأكد إن عندك هالبرامج منزلة على جهازك:

1. **Visual Studio 2022** (أو Visual Studio Code)
2. **SQL Server Express** (النسخة المجانية)
3. **.NET 8 SDK**

---

## 🚀 خطوات التشغيل

### الخطوة 1: افتح Terminal

اضغط `Windows + R`، واكتب `cmd` واضغط Enter.

أو ابحث عن "PowerShell" في قائمة Start.

---

### الخطوة 2: روح لمجلد المشروع

```bash
cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"
```

---

### الخطوة 3: تأكد إن .NET منزل

```bash
dotnet --version
```

لازم يطلعلك رقم مثل `8.0.xxx`. إذا ما طلع، نزل .NET 8 من: https://dotnet.microsoft.com/download

---

### الخطوة 4: نزل الـ Packages

```bash
dotnet restore
```

انتظر لين يخلص. لازم يطلع "Restore completed".

---

### الخطوة 5: تأكد من اتصال الـ Database

افتح ملف `appsettings.json` وشوف الـ connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EVotingSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

**ملاحظة:** إذا اسم الـ SQL Server عندك مختلف، غير `localhost\\SQLEXPRESS` لاسم السيرفر حقك.

---

### الخطوة 6: شغّل SQL Server

افتح terminal جديد واكتب:

```bash
net start MSSQL$SQLEXPRESS
```

إذا طلع "already started"، تمام! ✅

---

### الخطوة 7: أنشئ الـ Database (أول مرة بس)

```bash
dotnet ef database update
```

هذا الأمر بينشئ كل الـ tables تلقائياً.

**إذا طلعلك error عن Entity Framework، شغّل هذا الأمر أول:**

```bash
dotnet tool install --global dotnet-ef
```

بعدين جرب الخطوة 7 مرة ثانية.

---

### الخطوة 8: شغّل المشروع

```bash
dotnet run
```

انتظر لين تشوف هالرسالة:
```
Now listening on: http://localhost:5000
```

---

### الخطوة 9: افتح الموقع

افتح المتصفح (Chrome, Edge, Firefox) وروح لهذا الرابط:

```
http://localhost:5000
```

---

## 🔐 بيانات الدخول

### دخول الـ Admin
- **الرابط:** http://localhost:5000/Admin/Login
- **Username:** `admin`
- **Password:** `Admin@123`

### دخول الطالب
- **الرابط:** http://localhost:5000/Account/Login
- سجل حساب جديد أو استخدم حساب موجود

---

## 🛑 كيف توقف المشروع

اضغط `Ctrl + C` في الـ terminal اللي فيه المشروع شغال.

---

## 🔄 كيف تشغله مرة ثانية

1. افتح Terminal
2. روح لمجلد المشروع:
   ```bash
   cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"
   ```
3. شغّل المشروع:
   ```bash
   dotnet run
   ```
4. افتح المتصفح: http://localhost:5000

---

## ❌ مشاكل شائعة وحلولها

### المشكلة: "SQL Server not found"
**الحل:** تأكد إن SQL Server Express منزل وشغال:
```bash
net start MSSQL$SQLEXPRESS
```

### المشكلة: "Port 5000 already in use"
**الحل:** غير الـ port في ملف `Properties/launchSettings.json` أو أوقف البرنامج اللي مستخدم هذا الـ port.

### المشكلة: "dotnet not recognized"
**الحل:** نزل .NET 8 SDK من https://dotnet.microsoft.com/download

### المشكلة: "Cannot connect to database"
**الحل:** 
1. افتح SQL Server Management Studio (SSMS)
2. اتصل بـ `localhost\SQLEXPRESS`
3. تأكد إنك تشوف database اسمها `EVotingSystem`

---

## 📱 مرجع الأوامر السريع

| الإجراء | الأمر |
|---------|-------|
| روح لمجلد المشروع | `cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"` |
| نزل الـ packages | `dotnet restore` |
| حدّث الـ database | `dotnet ef database update` |
| شغّل المشروع | `dotnet run` |
| وقف المشروع | `Ctrl + C` |
| تحقق من نسخة .NET | `dotnet --version` |
| شغّل SQL Server | `net start MSSQL$SQLEXPRESS` |

---

## ✨ خلصت!

نظام التصويت الذكي لازم يكون شغال الحين! 🎉

- لوحة الـ Admin: http://localhost:5000/Admin/Dashboard
- لوحة الطالب: http://localhost:5000/Student/Dashboard
- الصفحة الرئيسية: http://localhost:5000

---

## 📋 ملخص سريع (Copy & Paste)

فقط انسخ هالأوامر وشغلها وحدة وحدة:

```bash
cd "C:\Users\Asus Tuf Gaming\E VOTING SYSTEM MRW3A@!"
```

```bash
dotnet restore
```

```bash
dotnet ef database update
```

```bash
dotnet run
```

بعدين افتح: http://localhost:5000

---

**تحتاج مساعدة؟** شوف رسالة الـ error زين وارجع لقسم المشاكل الشائعة فوق.

