namespace Framework.Network.Client.NetworkProtocol;

public class NetworkProtocol : INetworkProtocol
{
	private const byte _outgoingAuthorize = 0; //Field offset: 0x0
	private const byte _outgoingRequest = 1; //Field offset: 0x0
	private const byte _incomingRequest = 0; //Field offset: 0x0
	private const byte _incomingAck = 1; //Field offset: 0x0
	private const byte _incomingFail = 2; //Field offset: 0x0

	public NetworkProtocol() { }

	[NullableContext(1)]
	public override IMemoryOwner<Byte> EncodeAuthorize(int id, string destination, string peer, string token) { }

	public override IMemoryOwner<Byte> EncodeRequest(int id, ReadOnlySpan<Byte> payload) { }

	[NullableContext(1)]
	private static int GetAuthorizeSize(string destination, string peer, string token) { }

	[NullableContext(1)]
	private static int GetStringSize(string value) { }

	[NullableContext(1)]
	public override bool TryDecodePacket(IMemoryOwner<Byte> packet, out ProtocolPacket outPacket) { }

	private static bool TryRead(ref SpanReader reader, out int id, out ReadOnlySpan<Byte>& span) { }

}

