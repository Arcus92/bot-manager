using BotManager.Ai;
using BotManager.Altstream;
using BotManager.Discord;
using BotManager.Ollama;
using BotManager.OpenAi;
using BotManager.Runtime;
using BotManager.Runtime.Types.Services;
using BotManager.Runtime.Types.Services.Implementation;
using BotManager.WebServer;
using BotManager.WebServer.Router;
using BotManager.WebServer.Services;
using BotManager.WebServer.Services.Implementations;

// Register plugins
RuntimePlugin.Register();
DiscordPlugin.Register();
AiPlugin.Register();
OpenAiPlugin.Register();
OllamaPlugin.Register();
AltstreamPlugin.Register();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ITypeService, TypeService>();
builder.Services.AddSingleton<IConfigService, ConfigService>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.TypeInfoResolverChain.Add(ApiJsonSerializerContext.Default));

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