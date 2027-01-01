using BotManager.Ai;
using BotManager.Altstream;
using BotManager.Discord;
using BotManager.Ollama;
using BotManager.OpenAi;
using BotManager.Runtime;

const string tag = "Main";

var context = new RuntimeContext();

if (args.Length == 0)
{
    context.Logger.Error(tag, "No json files provided via command line arguments!");
    return -1;
}

// Register plugins
RuntimePlugin.Register();
DiscordPlugin.Register();
AiPlugin.Register();
OpenAiPlugin.Register();
OllamaPlugin.Register();
AltstreamPlugin.Register();

// Load each argument as JSON expression file
foreach (var configPath in args)
{
    context.Logger.Error(tag, $"Reading and executing '{configPath}'...");
    context.RootPath = Path.GetDirectoryName(configPath);

    var config = await IExpression.DeserializeAsync(configPath);

    // Run
    await context.ExecuteAsync(config);
}

context.Logger.Error(tag, "Execution finished. Waiting for exit...");

await Task.Delay(-1);
return 0;