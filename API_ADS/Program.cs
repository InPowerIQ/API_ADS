/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      20-May-2022              		    Initial - Oracle Connection Setup , JWT Authorization ,Action Filters , Swagger - Implementation

BharatiSenthil Kumar.C,             31-Jan-2025                         Implement Appsettings Encryption.
Dinesh Kumar M

------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_ADS.JWT;
using API_ADS.Services;
using BAL_ADS.Services;
using DAL_ADS.AES_Service;
using DAL_ADS.OracleConnectionServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Oracle.ManagedDataAccess.Client;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

ConfigurationManager configuration = builder.Configuration;
var env = configuration["Env"];
var key = Environment.GetEnvironmentVariable(env);
AESEncrypt boAES = new AESEncrypt(key + "|" + Convert.ToBase64String(new byte[16]), "Program.cs");
String decValue = string.Empty;

decValue = boAES.DecFromBase64(configuration["JWT:Key"]);
Environment.SetEnvironmentVariable("JWT:Key", decValue, EnvironmentVariableTarget.Process);

decValue = boAES.DecFromBase64(configuration["TFADeviceTrustTokenEncryptKey"]);
Environment.SetEnvironmentVariable("TFADeviceTrustTokenEncryptKey", decValue, EnvironmentVariableTarget.Process);

decValue = boAES.DecFromBase64(configuration["PWDPvtKey"]);
Environment.SetEnvironmentVariable("PWDPvtKey", decValue, EnvironmentVariableTarget.Process);

decValue = boAES.DecFromBase64(configuration["PIIEncPvtKey"]);
Environment.SetEnvironmentVariable("PIIEncPvtKey", decValue, EnvironmentVariableTarget.Process);

OracleDB.OracleConnection = boAES.DecFromBase64(builder.Configuration.GetConnectionString("ADSConn"));
OracleConfiguration.OracleDataSources.Add(boAES.DecFromBase64(configuration["OracleDataSource:TNSName"]), boAES.DecFromBase64(configuration["OracleDataSource:TNSDescriptor"]));
OracleConfiguration.BindByName = false; //Used for stored procedure 

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddTransient<IJWTRepository, JWTRepository>();
builder.Services.AddSingleton<ITFABAL, TFABAL>();
builder.Services.AddSingleton<IReportsBAL, ReportsBAL>();
builder.Services.AddSingleton<ICommonAppBAL, CommonAppBAL>();
builder.Services.AddSingleton<IDashboardWidgetBAL, DashboardWidgetBAL>();
builder.Services.AddSingleton<IPIIAPIKeyGenBAL, PIIAPIKeyGenBAL>();
builder.Services.AddSingleton<IAttBAL, AttBAL>();
builder.Services.AddSingleton<ILoginCredentialBAL, LoginCredentialBAL>();
builder.Services.AddSingleton<IADSNewUserRegistrationBAL, ADSNewUserRegistrationBAL>();
builder.Services.AddSingleton<IADSPortalUsersBAL, ADSPortalUsersBAL>();

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
    o.SaveToken = true;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["JWT:Issuer"],
        ValidAudience = configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };

    o.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context => {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("IS-TOKEN-EXPIRED", "true");
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddControllers(options =>
{
   options.Filters.Add(new ValidateModelAttribute());
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API_ADS",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
