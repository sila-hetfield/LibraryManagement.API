using LibraryManagement.API.Data;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.Middleware;
using LibraryManagement.API.Repositories.Implementations;
using LibraryManagement.API.Repositories.Interfaces;
using LibraryManagement.API.Services.Implementations;
using LibraryManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Hangfire;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext - appsettings.json'daki DefaultConnection kullaniliyor
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));
// Hangfire
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<LibraryJobService>();

// Repository katmani (Dependency Injection)
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Service katmani (Dependency Injection)
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

var app = builder.Build();
app.UseHangfireDashboard("/hangfire");

RecurringJob.AddOrUpdate<LibraryJobService>(
    "stok-kontrolu",
    service => service.StokKontrolu(),
    "*/15 * * * *");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global Exception Handling Middleware - pipeline'in en basinda olmali
app.UseExceptionHandlingMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
