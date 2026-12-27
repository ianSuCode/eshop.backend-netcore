using Eshop.Api;
using Eshop.Data;
using Eshop.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

// Configure the database context
// SQLite by default; set ConnectionStrings:SqlServer to use SQL Server instead
builder.Services.AddDbContext<EshopDbContext>(options => DatabaseSetup.Configure(options, builder.Configuration));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Install-Package(dotnet add package) Microsoft.AspNetCore.Authentication.JwtBearer
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // 透過這項宣告，就可以從 "sub" 取值並設定給 User.Identity.Name
        NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier",

        // 透過這項宣告，就可以從 "roles" 取值，並可讓 [Authorize] 判斷角色
        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",

        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],

        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Issuer"],

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,

        IssuerSigningKey = AuthService.GetSigningKey(builder.Configuration)
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

builder.Services.AddSingleton<AuthService>();

var app = builder.Build();

// Create the database and load the sample data on the first start
using (var scope = app.Services.CreateScope())
{
    SeedData.EnsureSeeded(scope.ServiceProvider.GetRequiredService<EshopDbContext>());
}

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

AppRoute.Setup(app);

app.Run();