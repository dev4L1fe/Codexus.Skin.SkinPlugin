using Codexus.Base1200.Plugin.Event;
using Codexus.Development.SDK.Connection;
using Codexus.Development.SDK.Enums;
using Codexus.Development.SDK.Extensions;
using Codexus.Development.SDK.Manager;
using Codexus.Development.SDK.Packet;
using DotNetty.Buffers;

namespace Codexus.Skin.Patch;

[RegisterPacket((EnumConnectionState) 4, EnumPacketDirection.ClientBound, new int[] {23, 25}, new EnumProtocolVersion[] {EnumProtocolVersion.V1200, (EnumProtocolVersion) 766}, false)]public class PatchSPacketPluginMessage : IPacket
{
    public string Identifier { get; set; } = string.Empty;
    public byte[] Payload { get; set; } = [];
    public EnumProtocolVersion ClientProtocolVersion { get; set; }

    public void ReadFromBuffer(IByteBuffer buffer)
    {
        Identifier = buffer.ReadStringFromBuffer(32767);
        Payload = buffer.ReadByteArrayReadableBytes();
    }

    public void WriteToBuffer(IByteBuffer buffer)
    {
        buffer.WriteStringToBuffer(Identifier, 32);
        buffer.WriteBytes(Payload);
    }

    public bool HandlePacket(GameConnection connection)
    {
        var context = EventManager.Instance.TriggerEvent(Base1200.Plugin.Base1200.PluginChannel,
            new EventPluginMessage(connection, EnumPacketDirection.ClientBound, Identifier, Payload));

        return context.IsCancelled;
    }
}