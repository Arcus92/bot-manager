using AltStreamLib.EventSub;
using AltStreamLib.EventSub.Chat.Models;
using BotManager.Runtime;
using BotManager.Runtime.Attributes;

namespace BotManager.Altstream.Expressions;

/// <summary>
///     <para>
///         Listens to Altstream channel events of <see cref="ChannelName" /> with the current token used by
///         <see cref="AltstreamInit" />.
///     </para>
///     <para>
///         Return type is <c>null</c>.
///     </para>
///     <example>
///         This JSON example hooks into the events of an Altstream channel and returns <c>null</c>:
///         <code>
/// { "$AltstreamChannel": { "ChannelName": { "$Env": "ALTSTREAM_CHANNEL_NAME" } } }
/// </code>
///     </example>
/// </summary>
[Serializable]
public sealed class AltstreamChannel : IExpression
{
    /// <summary>
    ///     The current channel name to listen to.
    /// </summary>
    private string? _channelName;

    /// <summary>
    ///     The operation context the plugin was initialized with.
    /// </summary>
    private RuntimeContext _context = new();

    /// <summary>
    ///     The Altstream event subscription client.
    /// </summary>
    private EventSubClient? _eventClient;

    /// <summary>
    ///     Gets and sets the channel name to subscribe events to.
    /// </summary>
    [ExpressionType(typeof(string))]
    public IExpression? ChannelName { get; set; }

    /// <summary>
    ///     <para>Gets and sets the expression that is executed once the channel received a message.</para>
    ///     <para>The bot account itself will not trigger this event.</para>
    ///     <para>
    ///         This sets <c>altstream.author.id</c>, <c>altstream.author.name</c>, <c>altstream.author.color</c>,
    ///         <c>altstream.author.pronouns</c>, <c>altstream.message.id</c> and <c>altstream.message.text</c> in the
    ///         event context.
    ///     </para>
    /// </summary>
    public IExpression? MessageReceived { get; set; }

    /// <summary>
    ///     <para>Gets and sets the expression that is executed once a user follows this channel.</para>
    ///     <para>
    ///         This sets <c>altstream.followedBy.id</c>, <c>altstream.followedBy.name</c>, <c>altstream.followedBy.color</c>
    ///         and <c>altstream.followedBy.pronouns</c> in the event context.
    ///     </para>
    /// </summary>
    public IExpression? FollowReceived { get; set; }

    /// <summary>
    ///     <para>Gets and sets the expression that is executed once this channel starts to raid another channel.</para>
    ///     <para>
    ///         This sets <c>altstream.raid.viewers</c>, <c>altstream.raid.countdownSeconds</c>, <c>altstream.raid.from.id</c>,
    ///         <c>altstream.raid.from.name</c>, <c>altstream.raid.from.pronouns</c>, <c>altstream.raid.to.id</c>,
    ///         <c>altstream.raid.to.name</c> and <c>altstream.raid.to.pronouns</c> in the event context.
    ///     </para>
    /// </summary>
    public IExpression? RaidStarted { get; set; }

    /// <summary>
    ///     <para>Gets and sets the expression that is executed once this channel ends to raid another channel.</para>
    ///     <para>
    ///         This sets <c>altstream.raid.viewers</c>, <c>altstream.raid.countdownSeconds</c>, <c>altstream.raid.from.id</c>,
    ///         <c>altstream.raid.from.name</c>, <c>altstream.raid.from.pronouns</c>, <c>altstream.raid.to.id</c>,
    ///         <c>altstream.raid.to.name</c> and <c>altstream.raid.to.pronouns</c> in the event context.
    ///     </para>
    /// </summary>
    public IExpression? RaidCancelled { get; set; }

    /// <summary>
    ///     <para>Gets and sets the expression that is executed once this channel is being raided by another channel.</para>
    ///     <para>
    ///         This sets <c>altstream.raid.viewers</c>, <c>altstream.raid.countdownSeconds</c>, <c>altstream.raid.from.id</c>,
    ///         <c>altstream.raid.from.name</c>, <c>altstream.raid.from.pronouns</c>, <c>altstream.raid.to.id</c>,
    ///         <c>altstream.raid.to.name</c> and <c>altstream.raid.to.pronouns</c> in the event context.
    ///     </para>
    /// </summary>
    public IExpression? RaidReceived { get; set; }


    /// <inheritdoc />
    public async Task<object?> ExecuteAsync(RuntimeContext context, Type? returnType)
    {
        _context = context;

        var altstream = context.GetAltstream();
        if (altstream is null)
        {
            context.Logger.Error(AltstreamPlugin.Tag, "AltstreamInit was not called before.");
            return null;
        }

        // Read the token
        var token = await context.ExecuteAsync<string>(altstream.Token);
        if (token is null)
            throw new ArgumentException("Token is null.");

        // Read the channel name
        _channelName = await context.ExecuteAsync<string>(ChannelName);
        if (_channelName is null)
            throw new ArgumentException("ChannelName is null.");

        _eventClient = new EventSubClient(_channelName, token);

        try
        {
            _eventClient.OnMessageReceived += OnMessageReceived;
            _eventClient.OnFollowReceived += OnFollowReceived;
            _eventClient.OnRaidStarted += OnRaidStarted;
            _eventClient.OnRaidCancelled += OnRaidCancelled;
            _eventClient.OnRaidReceived += OnRaidReceived;

            await _eventClient.ConnectAsync();
        }
        catch (Exception ex)
        {
            context.Logger.Error(AltstreamPlugin.Tag, $"Failed to connect to event sub client: {ex}");
        }

        return null;
    }

    /// <summary>
    ///     Handles any channel event, sets the context variable and invokes the expression.
    /// </summary>
    /// <param name="data">The event data.</param>
    /// <param name="expression">The event expression to execute.</param>
    private async void HandleEvent(Data data, IExpression? expression)
    {
        try
        {
            if (expression is null) return;

            var altstream = _context.GetAltstream();
            // Ignore message from the bot itself
            if (altstream?.BotName == data.Author?.Id) return;

            // Clones the context
            var context = new RuntimeContext(_context);

            context.Set("altstream.channelName", _channelName);
            context.Set("altstream.message.type", data.Type.ToString());

            if (data.Message is not null)
            {
                context.Set("altstream.message", data.Message);
                context.Set("altstream.message.id", data.Message.Id);
                context.Set("altstream.message.text", data.Message.Text);
            }

            if (data.Author is not null)
            {
                context.Set("altstream.author", data.Author);
                context.Set("altstream.author.id", data.Author.Id);
                context.Set("altstream.author.name", data.Author.DisplayName);
                context.Set("altstream.author.color", data.Author.Color);
                context.Set("altstream.author.pronouns", data.Author.Pronouns);
            }

            if (data.FollowedBy is not null)
            {
                context.Set("altstream.followedBy", data.FollowedBy);
                context.Set("altstream.followedBy.id", data.FollowedBy.Id);
                context.Set("altstream.followedBy.name", data.FollowedBy.DisplayName);
                context.Set("altstream.followedBy.color", data.FollowedBy.Color);
                context.Set("altstream.followedBy.pronouns", data.FollowedBy.Pronouns);
            }

            if (data.Raid is not null)
            {
                context.Set("altstream.raid", data.Raid);
                context.Set("altstream.raid.viewers", data.Raid.Viewers);
                context.Set("altstream.raid.countdownSeconds", data.Raid.CountdownSeconds);

                if (data.Raid.From is not null)
                {
                    context.Set("altstream.raid.from", data.Raid.From);
                    context.Set("altstream.raid.from.id", data.Raid.From.Id);
                    context.Set("altstream.raid.from.name", data.Raid.From.DisplayName);
                    context.Set("altstream.raid.from.pronouns", data.Raid.From.Pronouns);
                }

                if (data.Raid.To is not null)
                {
                    context.Set("altstream.raid.to", data.Raid.To);
                    context.Set("altstream.raid.to.id", data.Raid.To.Id);
                    context.Set("altstream.raid.to.name", data.Raid.To.DisplayName);
                    context.Set("altstream.raid.to.pronouns", data.Raid.To.Pronouns);
                }
            }

            await context.ExecuteAsync(expression);
        }
        catch (Exception ex)
        {
            _context.Logger.Error(AltstreamPlugin.Tag, $"Failed to handle channel event: {ex}");
        }
    }

    /// <summary>
    ///     A message was received from the current channel.
    /// </summary>
    /// <param name="data">The event data.</param>
    private void OnMessageReceived(Data data)
    {
        HandleEvent(data, MessageReceived);
    }

    /// <summary>
    ///     A user follows the current channel.
    /// </summary>
    /// <param name="data">The event data.</param>
    private void OnFollowReceived(Data data)
    {
        HandleEvent(data, FollowReceived);
    }

    /// <summary>
    ///     This channel is starting to raid another channel.
    /// </summary>
    /// <param name="data">The event data.</param>
    private void OnRaidStarted(Data data)
    {
        HandleEvent(data, RaidStarted);
    }

    /// <summary>
    ///     This channel is ended to raid another channel.
    /// </summary>
    /// <param name="data">The event data.</param>
    private void OnRaidCancelled(Data data)
    {
        HandleEvent(data, RaidCancelled);
    }

    /// <summary>
    ///     This channel was raided.
    /// </summary>
    /// <param name="data">The event data.</param>
    private void OnRaidReceived(Data data)
    {
        HandleEvent(data, RaidReceived);
    }
}