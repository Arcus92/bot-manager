using BotManager.Discord;
using BotManager.OpenAi;
using BotManager.Runtime;
using BotManager.WebServer.Router;
using BotManager.WebServer.Services;
using BotManager.WebServer.Services.Implementations;

// Register plugins
RuntimePlugin.Register();
DiscordPlugin.Register();
OpenAiPlugin.Register();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ITypeService, TypeService>();
builder.Services.AddSingleton<IConfigService, ConfigService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseApi();

app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();
