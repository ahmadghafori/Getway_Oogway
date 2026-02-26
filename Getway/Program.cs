using Domain.DBContext;
using Domain.Interfaces;
using Domain.Repository;
using Getway;
using Getway.DataAcess;
using Getway.Logger;
using Yarp.ReverseProxy.Configuration;
using Microsoft.AspNetCore.HttpOverrides;

// کد کنسول شما بدون تغییر
ASIConsole.WriteHeader();

var builder = WebApplication.CreateBuilder(args);

// --- فقط تنظیم پورت ۱۱۰ برای کسترل ---
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5005);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000", "https://localhost:3001", "http://localhost:5173", "https://gwadmin.sirshoo.ir")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("Authorization");
    });
});

builder.Logging.ClearProviders();
builder.Services.AddSingleton<ILoggerFactory>(sp => new CustomLoggerFactory());
builder.Services.AddMemoryCache();
builder.Services.AddReverseProxy().AddTransforms<CustomTransformer>();
builder.Services.AddSingleton<Context>();
builder.Services.AddSingleton<IRepositoryOfWork, RepositoryOfWork>();
builder.Services.AddSingleton<IConfigmanager, Configmanager>();
builder.Services.AddSingleton<CustomTransformer>();
builder.Services.AddSingleton<IProxyConfigProvider, DynamicProxyConfigProvider>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// برای اینکه بفهمد درخواست اصلی HTTP بوده یا HTTPS
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseCors("AllowSpecificOrigin");

// اجرای همزمان سواگر و یارپ
app.UseSwagger();
app.UseSwaggerUI();

app.MapReverseProxy();
app.MapControllers();

app.Run();