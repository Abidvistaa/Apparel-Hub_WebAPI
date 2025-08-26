using Application.Model;
using Application.Model.Models;
using Application.Repository;
using Application.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Register CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173",
            "https://amedig.optslab.com",
            "https://devui.n-1.info"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

//Start Code Part - JWT Bearer Token  
var key = "26456dkj[i753(947kdl90rioe]utu9405u9]fg";  // Use strong key in real apps

// Add Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = "Amedig",
        ValidAudience = "Amedig",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

        //token expires exactly at declared time from main function
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddAuthorization();
//End Code Part - JWT Bearer Token 

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Disable camelCase naming, keep PascalCase as in C# properties
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();

// Register DbContext
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repository Pattern
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register Service Layer (Dependency Inj)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserRoleService, UserRoleService>();
builder.Services.AddScoped<IWhiteBlackIPService, WhiteBlackIPService>();

builder.Services.AddScoped<IProductCodeService, ProductCodeService>();
builder.Services.AddScoped<IAcLogProductCodeService, AcLogProductCodeService>();

builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IAcLogVendorService, AcLogVendorService>();
builder.Services.AddScoped<IIncomingService, IncomingService>();
builder.Services.AddScoped<IAcLogIncomingService, AcLogIncomingService>();
builder.Services.AddScoped<IIncomingProductService, IncomingProductService>();
builder.Services.AddScoped<IAcLogIncomingProductService, AcLogIncomingProductService>();

builder.Services.AddScoped<ISorterTableService, SorterTableService>();
builder.Services.AddScoped<IAcLogSorterTableService, AcLogSorterTableService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAcLogEmployeeService, AcLogEmployeeService>();
builder.Services.AddScoped<IDropCodeService, DropCodeService>();
builder.Services.AddScoped<IAcLogDropCodeService, AcLogDropCodeService>();
builder.Services.AddScoped<IProcessingService, ProcessingService>();
builder.Services.AddScoped<IAcLogProcessingService, AcLogProcessingService>();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IAcLogCustomerService, AcLogCustomerService>();
builder.Services.AddScoped<IExportingAgentService, ExportingAgentService>();
builder.Services.AddScoped<IAcLogExportingAgentService, AcLogExportingAgentService>();
builder.Services.AddScoped<IForwardingAgentService, ForwardingAgentService>();
builder.Services.AddScoped<IAcLogForwardingAgentService, AcLogForwardingAgentService>();
builder.Services.AddScoped<IReceiverMailService, ReceiverMailService>();
builder.Services.AddScoped<IContainerService, ContainerService>();
builder.Services.AddScoped<IAcLogContainerService, AcLogContainerService>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductHistoryService, ProductHistoryService>();
builder.Services.AddScoped<IDeletedProductService, DeletedProductService>();
builder.Services.AddScoped<IProductOutService, ProductOutService>();
builder.Services.AddScoped<IProductOutHistoryService, ProductOutHistoryService>();
builder.Services.AddScoped<IReserveQtyService, ReserveQtyService>();

builder.Services.AddScoped<IHeadingWeightService, HeadingWeightService>();
builder.Services.AddScoped<IDeletedHeadingWeightService, DeletedHeadingWeightService>();
builder.Services.AddScoped<IWoodenBoxHeadingWeightService, WoodenBoxHeadingWeightService>();
builder.Services.AddScoped<IDeletedWoodenBoxHeadingWeightService, DeletedWoodenBoxHeadingWeightService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowSpecificOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
