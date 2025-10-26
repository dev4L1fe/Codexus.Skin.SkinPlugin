using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Codexus.Base108X.Plugin.Packet.Play.Server;
using Codexus.Base1200.Plugin.Event;
using Codexus.Cipher.Entities;
using Codexus.Cipher.Entities.WPFLauncher.NetGame.Skin;
using Codexus.Cipher.Entities.WPFLauncher.NetGame.Texture;
using Codexus.Cipher.Protocol;
using Codexus.Cipher.Skip32;
using Codexus.Development.SDK.Attributes;
using Codexus.Development.SDK.Connection;
using Codexus.Development.SDK.Entities;
using Codexus.Development.SDK.Enums;
using Codexus.Development.SDK.Extensions;
using Codexus.Development.SDK.Manager;
using Codexus.Development.SDK.Plugin;
using Codexus.Skin.Extensions;
using Codexus.Skin.Json;
using Codexus.Skin.Patch;
using DotNetty.Buffers;
using Serilog;

namespace Codexus.Skin;

[Plugin(
    "728B0E97-71E1-4F59-873B-4B9B6EF9729C",
    "Skin Plugin",
    "This plugin is used to skin the minecraft.",
    "dev4Life",
    "0.1.0",
    [
        "36D701B3-6E98-3E92-AF53-C4EC327B3A71", "A03D8FB4-2672-2A94-49DB-D5C0A0F447DB",
        "716925E5-FEEE-8199-5A7A-855D8E6BD85F"
    ])
]
public class SkinPlugin : IPlugin
{
    private const string SkinChannel = "netease:skin_channel";

    private static readonly Skip32Cipher Skip32Cipher = new("SaintSteve"u8.ToArray());
    private static readonly WPFLauncher X19 = new();

    private static object? _userManagerObj;
    private static MethodInfo? _lastUserMethod;

    public void OnInitialize()
    {
        var type = Type.GetType("Codexus.Gateway.Manager.UserManager, Codexus.Gateway");
        _userManagerObj = type?.GetProperty("Instance")?.GetValue(null);
        _lastUserMethod = type?.GetMethod("GetLastAvailableUser");

        if (_userManagerObj == null || _lastUserMethod == null)
        {
            Log.Error("Failed to get user manager.");
            return;
        }

        EventManager.Instance.RegisterHandler<EventPluginMessage>(
            Base1200.Plugin.Base1200.PluginChannel,
            context => HandlePluginMessageGeneric(context, context.Payload.ToPayload()));

        EventManager.Instance.RegisterHandler<Base108X.Plugin.Event.EventPluginMessage>(
            Base108X.Plugin.Base108X.PluginChannel,
            context => HandlePluginMessageGeneric(context, context.Payload.ToPayload()));

        EventManager.Instance.RegisterHandler<Base1122.Plugin.Event.EventPluginMessage>(
            Base1122.Plugin.Base1122.PluginChannel,
            context => HandlePluginMessageGeneric(context, context.Payload.ToPayload()));
    }

    private static void HandlePluginMessageGeneric<T>(T message, string payload) where T : class
    {
        dynamic internalMessage = message;

        if (VerifyChannel(internalMessage.Identifier, internalMessage.Direction))
        {
            return;
        }

        internalMessage.IsCancelled = true;

        _ = Task.Run(() =>
        {
            try
            {
                HandleSkinChannel(internalMessage.Connection, payload);
            }
            catch (Exception e)
            {
                Log.Error(e, "Failed to handle skin channel.");
            }
        });
    }

    private static void HandleSkinChannel(GameConnection connection, string payload)
    {
        var properties = JsonSerializer.Deserialize<SkinRequest>(payload);
        Log.Information("Skin Received: {0}", payload);

        if (properties == null)
        {
            Log.Error("Failed to deserialize skin request.");
            return;
        }

        var target = Skip32Cipher.ComputeUserIdFromUuid(properties.TargetId);
        var lastUser = GetLastUser();

        var textures = X19.GetSkinListInGame(lastUser.UserId, lastUser.AccessToken, new EntityUserGameTextureRequest
        {
            UserId = target.ToString(),
            ClientType = EnumGameClientType.Java,
        });

        foreach (var texture in textures.Where(s => s.SkinId.Length > 5))
        {
            var response = new SkinResponse
            {
                PlayerId = properties.TargetId,
                SkinId = texture.SkinId,
                SkinMode = (EnumSkinMode)texture.SkinMode
            };

            var components = X19.GetNetGameComponentDownloadList(lastUser.UserId, lastUser.AccessToken, texture.SkinId);
            var url = components.Data?.SubEntities.Select(sub => sub.ResUrl).FirstOrDefault();

            if (url == null)
            {
                continue;
            }

            response.SkinUrl = url;
            SendSkinResponse(connection, JsonSerializer.Serialize(response));
            return;
        }

        SendSkinResponse(connection, JsonSerializer.Serialize(new SkinResponse()));
    }

    private static bool VerifyChannel(string channel, EnumPacketDirection direction)
    {
        return channel != SkinChannel || direction != EnumPacketDirection.ServerBound;
    }

    private static EntityAvailableUser GetLastUser()
    {
        var user = _lastUserMethod?.Invoke(_userManagerObj, null);
        if (user != null)
        {
            return (EntityAvailableUser)user;
        }

        throw new Exception("Failed to get last user.");
    }

    private static void SendSkinResponse(GameConnection connection, string payload)
    {
        switch (connection.ProtocolVersion)
        {
            case EnumProtocolVersion.V108X:
                connection.ClientChannel.WriteAndFlushAsync(new SPacketPluginMessage
                {
                    Identifier = SkinChannel,
                    Payload = Unpooled.Buffer()
                        .WriteBytes(Encoding.UTF8.GetBytes(payload))
                });

                break;
            case EnumProtocolVersion.V1122:
                connection.ClientChannel.WriteAndFlushAsync(
                    new Base1122.Plugin.Packet.Play.Server.SPacketPluginMessage
                    {
                        Identifier = SkinChannel,
                        Payload = Unpooled.Buffer()
                            .WriteBytes(Encoding.UTF8.GetBytes(payload))
                    });
                break;
            case EnumProtocolVersion.V1200:
                connection.ClientChannel.WriteAndFlushAsync(new PatchSPacketPluginMessage
                {
                    Identifier = SkinChannel,
                    Payload = Encoding.UTF8.GetBytes(payload)
                });
                break;
            case EnumProtocolVersion.V1206:

                connection.ClientChannel.WriteAndFlushAsync(new PatchSPacketPluginMessage
                {
                    Identifier = SkinChannel,
                    Payload = Encoding.UTF8.GetBytes(payload)
                });
                break;
            
            case EnumProtocolVersion.None:
            case EnumProtocolVersion.V1076:
            case EnumProtocolVersion.V1165:
            case EnumProtocolVersion.V1180:
            case EnumProtocolVersion.V1210:
                
            default:
                Log.Error("Unsupported version: {Version}", connection.ProtocolVersion);
                break;
        }
    }
}