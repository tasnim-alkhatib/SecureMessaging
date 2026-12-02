using System.Buffers.Binary;

namespace SecureMessaging;

public sealed record Packet(CipherAlgorithm Algorithm, byte[] Payload);

// Wire format: [1 byte algorithm][4 bytes payload length][payload]
public static class MessageProtocol
{
    private const int HeaderSize = 5;
    private const int MaxPayloadSize = 1_048_576;

    public static async Task SendAsync(Stream stream, Packet packet)
    {
        byte[] header = new byte[HeaderSize];
        header[0] = (byte)packet.Algorithm;
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(1), packet.Payload.Length);

        await stream.WriteAsync(header);
        await stream.WriteAsync(packet.Payload);
    }

    public static async Task<Packet> ReceiveAsync(Stream stream)
    {
        byte[] header = new byte[HeaderSize];
        await stream.ReadExactlyAsync(header);

        var algorithm = (CipherAlgorithm)header[0];
        int length = BinaryPrimitives.ReadInt32BigEndian(header.AsSpan(1));

        if (!Enum.IsDefined(algorithm) || length is <= 0 or > MaxPayloadSize)
            throw new InvalidDataException("Invalid packet header.");

        byte[] payload = new byte[length];
        await stream.ReadExactlyAsync(payload);

        return new Packet(algorithm, payload);
    }
}
