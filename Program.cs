using LibraryApi.Data;
using LibraryApi.Exceptions;
using LibraryApi.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON
builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Services
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IBookService, BookService>();

// Error handling (ProblemDetails)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// CORS (عدّله حسب الفرونت بتاعك)
builder.Services.AddCors(options =>
    options.AddPolicy("Default", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// إنشاء قاعدة البيانات + البيانات الأولية
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // للتطوير فقط. للإنتاج استخدم Migrations (راجع README)
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();            // /openapi/v1.json
    app.MapScalarApiReference(); // /scalar/v1
}

app.UseHttpsRedirection();
app.UseCors("Default");
app.UseAuthorization();
app.MapControllers();

app.Run();
