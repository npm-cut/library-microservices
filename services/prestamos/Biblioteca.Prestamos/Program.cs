using Microsoft.EntityFrameworkCore;
using Biblioteca.Prestamos.Models;
using Biblioteca.Prestamos.Repositories;
using Biblioteca.Prestamos.Middleware;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection.Metadata;
using Asp.Versioning;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Conexión a la base de datos (la cadena viene de la variable de entorno)
builder.Services.AddDbContext<BibliotecaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MiConexion")));
// Repositorios 
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddHttpClient<Biblioteca.Prestamos.Clients.ICatalogoClient, Biblioteca.Prestamos.Clients.CatalogoClient>(c => { c.BaseAddress = new Uri((builder.Configuration["Services:CatalogoUrl"] ?? "http://localhost:5002").TrimEnd('/') + "/"); c.Timeout = TimeSpan.FromSeconds(3); });
builder.Services.AddHttpClient<Biblioteca.Prestamos.Clients.IMultasClient, Biblioteca.Prestamos.Clients.MultasClient>(c => { c.BaseAddress = new Uri((builder.Configuration["Services:MultasUrl"] ?? "http://localhost:5005").TrimEnd('/') + "/"); c.Timeout = TimeSpan.FromSeconds(3); });
builder.Services.AddHttpClient<Biblioteca.Prestamos.Clients.IReservasClient, Biblioteca.Prestamos.Clients.ReservasClient>(c => { c.BaseAddress = new Uri((builder.Configuration["Services:ReservasUrl"] ?? "http://localhost:5004").TrimEnd('/') + "/"); c.Timeout = TimeSpan.FromSeconds(3); });


// Configuracion JWT (Los valores vienen de variables de entorno)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                       builder.Configuration["Jwt:Key"]
                       ?? throw new InvalidOperationException("Falta la variable Jwt__Key")))
        };
    });

builder.Services.AddControllers();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader(); // versión en la URL
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega solo el token (sin la palabra token)"
    });
    c.AddSecurityRequirement(Document => new Microsoft.OpenApi.OpenApiSecurityRequirement
    {
        [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", Document)] = new List<string>()
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
