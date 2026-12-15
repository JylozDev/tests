namespace Game.Steam;

[IsReadOnly]
public struct SteamTransactionResponse
{
	public readonly ulong OrderId; //Field offset: 0x0
	public readonly bool Authorized; //Field offset: 0x8

	public SteamTransactionResponse(ulong orderId, bool authorized) { }

}

