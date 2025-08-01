using SamanLoginProject.Server.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SamanLoginProject.Server.Application;
using SamanLoginProject.Server.Domain.Users;
using SamanLoginProject.Server.Infrastructure;
using SamanLoginProject.Server.Infrastructure.Domain.Users;
using System;
using System.Text;
using SamanLoginProject.Server.Tools;
using SamanLoginProject.Server.Contracts.Interfaces;
using SamanLoginProject.Server.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//اینجا تزریق وابستگی رو رجیستر کردم
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IHashService, HashService>();
builder.Services.AddSingleton<ITokenService, TokenService>();

//اینو برای این که انتیتی فریمورک ازش استفاده کنه
builder.Services.AddDbContext<SamanLoginProjectDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// این قسمت رو برای این که کلاینت از یک دومین دیگه بتونه به سرور با پورت دیگه ریکوست بفرسته
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("https://localhost:5173") 
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//این قسمت رو برای بررسی توکن گذاشتم
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
        };
    });

var app = builder.Build();

//این خودش دیتابیس رو بر اساس میگریشنی که ساختم اگر دیتابیس وجود نداشته باشه میسازه
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SamanLoginProjectDbContext>();
    db.Database.Migrate(); 
}

app.UseCors("AllowSpecificOrigin");
app.UseDefaultFiles();
app.UseStaticFiles();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//این میدلور رو برای هندل کردن خطاها گذاشتم
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
