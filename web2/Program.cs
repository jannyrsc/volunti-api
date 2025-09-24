using web2.Config;
using web2.Repository.Autenticacao;
using web2.Repository.Endereco.Cidade;
using web2.Repository.Endereco.estado;
using web2.Repository.Endereco.Estado;
using web2.Repository.Vaga;
using web2.Service.vaga;
using web2.Service.vaga.impl;
using web2.Service.viacep;
using web2.Service.viacep.impl;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using web2.Service.Seguranca;
using web2.Service.autenticacao;
using web2.Service.autenticacao.impl;
using System.Security.Claims;
using web2.Service.Autenticacao.Impl;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//config
builder.Services.AddTransient<IStartupFilter, InputDePerfis>();
builder.Services.AddHttpContextAccessor();

var key = Encoding.ASCII.GetBytes(web2.Config.Key.Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

//swagger

builder.Services.AddSwaggerGen(c =>
{

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
    {
        new OpenApiSecurityScheme
        {
        Reference = new OpenApiReference
            {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
            },
            Scheme = "oauth2",
            Name = "Bearer",
            In = ParameterLocation.Header,

        },
        new List<string>()
        }
    });
});


//repo
builder.Services.AddTransient<IVagaRepository, VagaRepository>();
builder.Services.AddTransient<ICidadeRepository, CidadeRepository>();
builder.Services.AddTransient<IEstadoRepository, EstadoRepository>();
builder.Services.AddTransient<IPerfilRepository, PerfilRepository>();
builder.Services.AddTransient<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddTransient<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddTransient<ICandidatoRepository, CandidatoRepository>();
builder.Services.AddTransient<IVagaCandidatoRepository, VagaCandidatoRepository>();
builder.Services.AddTransient<ICurriculoRepository, CurriculoRepository>();

//services
builder.Services.AddScoped<VagaServiceImpl>(); // Registra a implementação diretamente
builder.Services.AddScoped<TokenServiceImpl>(); // Registra a implementação diretamente
builder.Services.AddScoped<AtenticacaoServiceImpl>(); // Registra a implementação diretamente
builder.Services.AddScoped<AutenticacaoBase>();

builder.Services.AddScoped<ICurriculoService, CurriculoServiceImpl>();
builder.Services.AddScoped<IViaCepService, VIaCepServiceImpl>(); // Registra a interface e sua implementação
builder.Services.AddTransient<IEmpresaService, EmpresaServiceImpl>();
builder.Services.AddTransient<ICandidatoService, CandidatoServiceImpl>();
builder.Services.AddTransient<IUsuarioService, UsuarioServiceImpl>();

//#cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirAngular",
        policy => policy.WithOrigins("*")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});


var app = builder.Build();
app.UseCors("PermitirAngular");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler("/error-development");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
