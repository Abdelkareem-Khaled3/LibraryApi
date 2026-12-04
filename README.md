# Library API (.NET 10)

Web API لإدارة الكتب والمؤلفين: ASP.NET Core + EF Core (SQL Server) + Controllers + Services.

## التشغيل
```bash
dotnet restore
dotnet run
```
بعدها افتح: `https://localhost:<port>/scalar/v1`
(قاعدة البيانات `LibraryDb` بتتعمل تلقائياً على SQL Server ومعاها بيانات تجريبية)

## الـ Endpoints
| Method | Route | الوصف |
|---|---|---|
| GET | /api/authors | كل المؤلفين |
| GET | /api/authors/{id} | مؤلف واحد |
| POST | /api/authors | إضافة مؤلف |
| PUT | /api/authors/{id} | تعديل مؤلف |
| DELETE | /api/authors/{id} | حذف (409 لو عنده كتب) |
| GET | /api/books?search=&authorId=&page=&pageSize= | الكتب مع بحث وpagination |
| GET | /api/books/{id} | كتاب واحد |
| POST | /api/books | إضافة كتاب |
| PUT | /api/books/{id} | تعديل كتاب |
| DELETE | /api/books/{id} | حذف كتاب |

## هيكل المشروع
- `Controllers/` : استقبال الطلبات
- `Services/` : منطق التطبيق
- `Data/` : AppDbContext وSeed
- `Models/` : كيانات قاعدة البيانات
- `DTOs/` : الـ Requests/Responses وال validation
- `Exceptions/` : أخطاء مخصصة + معالج مركزي (404/409/500)

## الـ Connection String (appsettings.json)
- SQL Server عادي (Windows Auth): `Server=.;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;`
- SQL Express: `Server=.\\SQLEXPRESS;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;`
- LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;`
- بـ username/password: `Server=.;Database=LibraryDb;User Id=sa;Password=YourPass;TrustServerCertificate=True;`

## استخدام Migrations (بدل EnsureCreated)
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```
وبعدها في `Program.cs` غيّر `db.Database.EnsureCreated();` إلى `db.Database.Migrate();`
