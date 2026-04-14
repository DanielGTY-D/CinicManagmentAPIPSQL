using System.Text;
using Application.Middlewares;
using Application.Services;
using Application.Services.Interfaces;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using dotenv.net;
using dotenv.net.Utilities;
using Infrastructure.External.Cloudinary;

// utilizar variables de entorno
DotEnv.Fluent()
    .WithExceptions()
    .WithEnvFiles("C:\\Users\\creep\\Downloads\\projects\\me_lab\\my_projects\\ClinicMangmentAPIPSQL\\Infrastructure\\.env")
    .WithTrimValues()
    .Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISpecialityService, SpecialityService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<INominaService, NominaService>();
builder.Services.AddScoped<IMedicalHistoryService, MedicalHistoryService>();
builder.Services.AddScoped<IInsuranceService, InsuranceService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IDoctorScheduleService, DoctorScheduleService>();
builder.Services.AddScoped<IDiagnosticService, DiagnosticService>();
builder.Services.AddScoped<IConsultngRoomService, ConsultingRoomService>();
builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IAuthService, AuthService>();
//servicio de jwt
builder.Services.AddScoped<ITokenService, TokenService>();
// Servicio de subida de imagenes 
builder.Services.AddScoped<IUploadImageService, UploadImageService>();

// Registrar UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// definir la politica de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Configuracion JWT 
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero // ⏱️ Sin tolerancia de expiración
    };
    
    // Manejo customizado de errores
    options.Events = new JwtBearerEvents
    {
        // Token inválido, expirado o ausente → 401
        OnChallenge = async context =>
        {
            context.HandleResponse(); // Evita la respuesta default

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var error = context.AuthenticateFailure?.Message ?? "Token inválido o ausente";

            // Detectar si fue por expiración específicamente
            if (context.AuthenticateFailure is SecurityTokenExpiredException)
            {
                await context.Response.WriteAsJsonAsync(new
                {
                    status = 401,
                    error = "Token expirado",
                    message = "Tu sesión ha expirado, vuelve a iniciar sesión"
                });
                return;
            }

            await context.Response.WriteAsJsonAsync(new
            {
                status = 401,
                error = "No autorizado",
                message = "Token inválido o ausente"
            });
        },
        // Token válido pero el rol no tiene permiso → 403
        OnForbidden = async context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                status = 403,
                error = "Acceso denegado",
                message = "No tienes permisos para acceder a este recurso"
            });
        },
    };
});

builder.Services.AddAuthorization();

// Agregar JWT Autorizacion a swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Mi API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Ingresa el token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Que .net recoga las variables automaticamente 
builder.Configuration.AddEnvironmentVariables();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("ReactApp");

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();