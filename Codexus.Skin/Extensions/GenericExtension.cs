using System.Text;
using Codexus.Development.SDK.Extensions;
using DotNetty.Buffers;

namespace Codexus.Skin.Extensions;

public static class GenericExtension
{
    public static string ToPayload(this IByteBuffer buffer)
    {
        return Encoding.UTF8.GetString(buffer.ReadByteArrayReadableBytes());
    }
    
    public static string ToPayload(this byte[] buffer)
    {
        return Encoding.UTF8.GetString(buffer);
    }
}