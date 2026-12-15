namespace Framework.Network.Client.NetworkProtocol;

[NullableContext(1)]
public interface INetworkProtocol
{

	public IMemoryOwner<Byte> EncodeAuthorize(int id, string destination, string peer, string token) { }

	[NullableContext(0)]
	public IMemoryOwner<Byte> EncodeRequest(int id, ReadOnlySpan<Byte> payload) { }

	public bool TryDecodePacket(IMemoryOwner<Byte> packet, out ProtocolPacket outPacket) { }

}

