# 📁 MVCTask — ASP.NET Core MVC Project Summary

## ✅ Task 1 — Notification Layout

**File:** `Views/Shared/_Layout.cshtml`

- شريط navbar علوي مع **🔔 Notification Bell**
- Badge بيعرض عدد الإشعارات غير المقروءة مع **animation pulse**
- Dropdown يعرض كل الإشعارات مع الأيقونة والوقت
- زرار **Mark All as Read** و click على إشعار بيعمله read
- Toast notification بيظهر عند نجاح أي عملية (TempData)
- كل الـ AJAX calls بتتم عبر `NotificationController`

---

## ✅ Task 2 — Form Validation (DataAnnotations in each Model)

### `Models/Product.cs`
| Property | Annotations |
|----------|------------|
| Name | `[Required]`, `[MinLength(3)]`, `[MaxLength(100)]`, **Custom: `[NotStartWithNumber]`** |
| Description | `[Required]`, `[MaxLength(500)]` |
| Price | `[Required]`, `[Range(0.01, 99999.99)]`, `[DataType(Currency)]` |
| Stock | `[Required]`, `[Range(0, int.MaxValue)]` |
| Category | `[Required]` |

### `Models/RegisterViewModel.cs`
| Property | Annotations |
|----------|------------|
| FullName | `[Required]`, `[MinLength(3)]`, **Custom: `[NotStartWithNumber]`** |
| Username | `[Required]`, `[MinLength(4)]`, **Custom: `[NoSpaces]`** |
| Email | `[Required]`, `[EmailAddress]` |
| Password | `[Required]`, `[MinLength(8)]`, `[DataType(Password)]` |
| ConfirmPassword | `[Required]`, `[Compare("Password")]` |
| Age | `[Required]`, **Custom: `[AgeRange(18, 100)]`** |
| PhoneNumber | `[Required]`, `[Phone]` |

---

## ✅ Task 3 — Custom Validation Attributes

**File:** `Validators/NoSpacesAttribute.cs`

### 1. `[NoSpaces]`
- يمنع وجود مسافات في الحقل
- مستخدم على: `Username`

### 2. `[AgeRange(min, max)]`
- يتحقق إن العمر بين حدين معينين
- مستخدم على: `Age` (18 → 100)

### 3. `[NotStartWithNumber]`
- يمنع البدء برقم
- مستخدم على: `FullName`, `Product.Name`

كل Validator بيرث من `ValidationAttribute` ويـ override `IsValid()`.

---

## ✅ Task 4 — Repository Design Pattern + SOLID (SRP, OCP, LSP)

### المبادئ المطبقة:

| مبدأ | التطبيق |
|------|---------|
| **SRP** (Single Responsibility) | كل class عنده مسؤولية واحدة: `ProductRepository` بس بيتعامل مع Products |
| **OCP** (Open/Closed) | `IRepository<T>` مغلق للتعديل، مفتوح للتوسع عبر `IProductRepository` |
| **LSP** (Liskov Substitution) | `ProductRepository` يستبدل `IProductRepository` بأمان بدون كسر أي كود |
| **DIP** (Dependency Inversion) — bonus | Controllers بتعتمد على Interfaces مش Implementations |

### هيكل الـ Repository:

```
Repositories/
├── Interfaces/
│   ├── IRepository<T>           ← Generic CRUD interface
│   ├── IProductRepository       ← يمتد من IRepository + Search/Category
│   └── INotificationRepository  ← يمتد من IRepository + MarkAsRead
└── Implementations/
    ├── ProductRepository        ← In-Memory (يُستبدل بـ EF بسهولة)
    └── NotificationRepository   ← In-Memory
```

### تسجيل الـ DI في `Program.cs`:
```csharp
builder.Services.AddScoped<IProductRepository,      ProductRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
```

---

## 📂 Project Structure

```
MVCTask/
├── Controllers/
│   ├── HomeController.cs
│   ├── ProductController.cs
│   ├── AccountController.cs
│   └── NotificationController.cs
├── Models/
│   ├── Product.cs
│   ├── RegisterViewModel.cs
│   └── Notification.cs
├── Validators/
│   └── NoSpacesAttribute.cs        ← 3 Custom Validators
├── Repositories/
│   ├── Interfaces/
│   │   ├── IRepository.cs
│   │   ├── IProductRepository.cs
│   │   └── INotificationRepository.cs
│   └── Implementations/
│       ├── ProductRepository.cs
│       └── NotificationRepository.cs
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml          ← Notification Layout
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── Home/Index.cshtml
│   ├── Product/{Index,Create,Edit,Details}.cshtml
│   └── Account/Register.cshtml
└── Program.cs                      ← DI Registration
```

---

## 🚀 How to Run

```bash
cd MVCTask
dotnet run
# Open: https://localhost:5001
```
