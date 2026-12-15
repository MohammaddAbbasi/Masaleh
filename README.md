# سامانه فروش، مدیریت و برآورد مصالح ساختمانی (مصالح حبیب‌خانی)

طراحی و پیاده‌سازی سامانه تحت وب فروش و مدیریت مصالح ساختمانی با قابلیت برآورد مقدار مصالح موردنیاز، مبتنی بر **`.NET 9`** و معماری **۴ لایه** در سولوشن `HabibKhani-Project/HabibKhani-Project.sln`.

---

## معماری ۴ پروژه (لایه‌ها)

```text
Front (Blazor WebAssembly - .NET 9)
   │  HTTP / JSON + JWT Bearer
   ▼
Api (ASP.NET Core Web API - .NET 9)
   ├──► CoreApp (Domain + Business Logic - .NET 9، بدون وابستگی خارجی)
   └──► Database (EF Core 9 + SQL Server - .NET 9)
           └──► CoreApp (Dependency Inversion)
```

| پروژه | نوع | مسئولیت اصلی |
|---|---|---|
| **`CoreApp`** | Class Library (`.NET 9`) | موجودیت‌ها (Entities)، Enumها، DTOها، اینترفیس‌های Repository/Service، منطق کسب‌وکار، موتور محاسبه برآورد مصالح و هش رمز عبور (PBKDF2-HMAC-SHA256) |
| **`Database`** | Class Library (`.NET 9`) | `MasalehDbContext`، تنظیمات Fluent API، پیاده‌سازی Repository و Unit of Work، `DbInitializer` (ساخت خودکار جداول و داده‌های اولیه) و اسکریپت معادل SQL در `Database/Scripts/InitMasalehDb.sql` |
| **`Api`** | ASP.NET Core Web API (`.NET 9`) | کنترلرهای REST، احراز هویت JWT و سطح دسترسی (`Admin` / `Customer`)، CORS، مدیریت متمرکز خطاها و مستندات OpenAPI/Swagger |
| **`Front`** | Blazor WebAssembly (`.NET 9`) | رابط کاربری فارسی راست‌به‌چپ (RTL)، کاتالوگ و فیلتر، مقایسه محصولات، برآوردگر مصالح، سبد خرید و ثبت سفارش، حساب کاربری و پنل مدیریت |

---

## امکانات پیاده‌سازی‌شده

- **فروشگاه و کاتالوگ:** صفحه اصلی، دسته‌بندی‌ها، جست‌وجو، فیلتر بر اساس دسته‌بندی/برند/بازه قیمت/فقط موجودها، مرتب‌سازی و صفحه‌بندی سمت سرور.
- **صفحه جزئیات محصول:** نمایش جدول مشخصات فنی (استاندارد ملی، ابعاد، وزن، رده مقاومت)، وضعیت موجودی و محصولات مشابه.
- **مقایسه محصولات:** مقایسه هم‌زمان تا ۴ کالا با برجسته‌سازی کمترین قیمت و ردیف‌های دارای تفاوت مشخصات فنی.
- **برآوردگر هوشمند مصالح:** پشتیبانی از ۶ عملیات ساختمانی (دیوارچینی آجری، دیوارچینی بلوک سیمانی، بتن‌ریزی با عیارهای مختلف + گزینه حجم از متراژ×ضخامت و تقریب میلگرد ۱۴، گچ‌کاری، سیمان‌کاری، کاشی و سرامیک‌کاری با چسب یا ملات)، محاسبه مقدار خالص و با احتساب پرت قابل تنظیم، اتصال به کالاهای فروشگاه، برآورد هزینه کل، افزودن یک‌جا به سبد خرید، چاپ/PDF و ذخیره سوابق برای کاربران واردشده.
- **سبد خرید و سفارش:** ذخیره در `localStorage`، محاسبه قیمت و هزینه حمل در سمت سرور داخل تراکنش دیتابیس، کسر خودکار موجودی، صدور کد پیگیری، رسید قابل چاپ و امکان لغو سفارش `Pending` با بازگشت خودکار موجودی.
- **احراز هویت و حساب کاربری:** ثبت‌نام و ورود با JWT، پروفایل، تغییر رمز عبور و صفحه «سفارش‌های من».
- **پنل مدیریت (`/admin`):** داشبورد KPI و هشدار کم‌موجودی، CRUD کامل محصولات (با مشخصات فنی پویا و ویرایش سریع قیمت/انبار)، مدیریت دسته‌بندی‌ها، مدیریت سفارش‌ها و تغییر وضعیت، مدیریت ضرایب و فرمول‌های برآورد، و مدیریت کاربران.

---

## پیش‌نیازها

- **Visual Studio 2022** (نسخه `17.12` یا بالاتر) یا **`.NET 9 SDK`**
- **SQL Server** (یا **SQL Server LocalDB** که همراه Visual Studio نصب می‌شود)

---

## راهنمای اجرا

### ۱. تنظیم رشته اتصال SQL Server
در فایل `HabibKhani-Project/Api/appsettings.json` مقدار پیش‌فرض روی `LocalDB` تنظیم شده است:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MasalehDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

در صورت استفاده از SQL Server اصلی یا Express، یکی از الگوهای زیر را جایگزین کنید:
- سرور پیش‌فرض: `Server=.;Database=MasalehDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
- نسخه Express: `Server=.\\SQLEXPRESS;Database=MasalehDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

> **ایجاد دیتابیس:** هنگام اولین اجرای پروژه `Api`، دیتابیس `MasalehDb`، تمام جدول‌ها و داده‌های اولیه (۶ دسته‌بندی، ۱۸ محصول با مشخصات فنی، فرمول‌های برآورد، ۲ کاربر نمونه و ۱ سفارش نمونه) به‌صورت خودکار توسط `DbInitializer` ساخته می‌شوند.  
> همچنین اگر مایل به استفاده از **EF Core Migrations** هستید، پیش از اولین اجرا در *Package Manager Console* (با `Startup Project = Api`) دستور زیر را بزنید:
> ```powershell
> Add-Migration InitialCreate -Project Database -StartupProject Api
> Update-Database -Project Database -StartupProject Api
> ```
> اسکریپت T-SQL معادل نیز در `HabibKhani-Project/Database/Scripts/InitMasalehDb.sql` قرار دارد.

### ۲. اجرای هم‌زمان در Visual Studio 2022
1. فایل `HabibKhani-Project/HabibKhani-Project.sln` را باز کنید.
2. روی سولوشن راست‌کلیک کرده و **Configure Startup Projects** را بزنید.
3. گزینه **Multiple startup projects** را انتخاب کرده و هر دو پروژه **`Api`** و **`Front`** را روی **Start** قرار دهید (ترجیحاً با پروفایل `https` برای هر دو، یا `http` برای هر دو).
4. کلید **F5** (یا `Ctrl+F5`) را بزنید.

آدرس‌های پیش‌فرض:
- **وب‌سایت (Front):** `https://localhost:7040` (یا `http://localhost:5210`)
- **Swagger / API:** `https://localhost:7285/swagger` (یا `http://localhost:5282/swagger`)

*(فرانت به‌طور خودکار در صورت اجرا روی `http://localhost:5210` به `http://localhost:5282` و در حالت `https` به `https://localhost:7285` متصل می‌شود. در صورت تغییر پورت، `ApiBaseUrl` را در `Front/wwwroot/appsettings.json` ویرایش کنید.)*

### ۳. اجرا با خط فرمان (CLI)
در دو ترمینال مجزا از پوشه `HabibKhani-Project`:
```bash
dotnet run --project Api --launch-profile https
dotnet run --project Front --launch-profile https
```

---

## حساب‌های نمونه (محیط توسعه)

| نقش | ایمیل | رمز عبور |
|---|---|---|
| **مدیر سامانه (Admin)** | `admin@masaleh.ir` | `Admin@1234` |
| **مشتری (Customer)** | `user@masaleh.ir` | `User@1234` |

---

## خلاصه نقاط پایانی API

- **Auth:** `POST /api/auth/register` · `POST /api/auth/login` · `GET/PUT /api/auth/me` · `POST /api/auth/change-password`
- **Categories:** `GET /api/categories` · `GET /api/categories/{id}` · `POST/PUT/DELETE` (Admin)
- **Products:** `GET /api/products` · `GET /api/products/{id}` · `GET /api/products/{id}/related` · `GET /api/products/compare?ids=...` · `GET /api/products/brands` · `POST/PUT/DELETE` & `PATCH /api/products/{id}/inventory` (Admin)
- **Orders:** `POST /api/orders` · `GET /api/orders/my` · `GET /api/orders/{id}` · `POST /api/orders/{id}/cancel` · `GET /api/orders` & `PATCH /api/orders/{id}/status` (Admin)
- **Estimator:** `GET /api/estimator/operations` · `POST /api/estimator/calculate` · `GET /api/estimator/history` · `DELETE /api/estimator/history/{id}` · `GET/PUT /api/estimator/formulas` (Admin)
- **Dashboard & Users (Admin):** `GET /api/dashboard/summary` · `GET /api/users` · `PATCH /api/users/{id}/status`
- **Health:** `GET /api/health`

---

## نکته امنیتی پیش از انتشار نهایی
مقدار `Jwt:Key` در `Api/appsettings.json` صرفاً برای محیط توسعه است. برای استقرار روی سرور، کلید جدید و تصادفی (حداقل ۳۲ کاراکتر) را از طریق **Environment Variables** (`Jwt__Key`) یا **User Secrets** تنظیم کنید و دامنه‌های مجاز `Cors:AllowedOrigins` را به دامنه واقعی سایت محدود نمایید.
