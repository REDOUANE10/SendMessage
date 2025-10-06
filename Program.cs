using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using MonApiCore.Data;
using MonApiCore.Service;
using MonApiCore.SinglR;
using MonApiCore.Interface;
using MonApiCore.Log;
using Microsoft.IdentityModel.Tokens;
using MonApiCore.Security;
using MonApiCore.MyDataWebSocket;
var builder = WebApplication.CreateBuilder(args);
// Ajoute la configuration PostgreSQL ici :
builder.Services.AddDbContext<TetraDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// Le reste de ta config...

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICommunicationService, CommunicationService>();
builder.Services.AddScoped<IncidentService>();
builder.Services.AddSingleton<Logger>();
builder.Services.AddSingleton<AlertManager>();

builder.Services.AddControllers();
builder.Services.AddSignalR();

// ** AJOUTE CETTE LIGNE **
builder.Services.AddSwaggerGen(c =>
{
    c.SchemaGeneratorOptions.UseInlineDefinitionsForEnums = true;
});

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes("YourSuperSecretKeyHere"))
        };
        options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Allow JWT in SignalR query string
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    (path.StartsWithSegments("/tetraHub")))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.Configure<SFPGOptions>(builder.Configuration.GetSection("SFPG"));
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseWebSockets();


app.Use(async (context, next) =>
{
    if (context.WebSockets.IsWebSocketRequest && context.Request.Path.StartsWithSegments("/ws"))
    {
        var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        MyWebSocket test = new MyWebSocket();
        await test.Echo(context, webSocket); // Méthode à créer ou intégrer
    }
    else
    {
        await next();
    }
});
app.UseStaticFiles(); // pour servir wwwroot
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<TetraHub>("/tetraHub");


app.Run();