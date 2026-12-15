namespace Game.Global;

public class DisconnectInfoModel
{
	private const long LockEffectTime = 5000; //Field offset: 0x0
	private readonly ReceivedRequestsModel _packetReceivedModel; //Field offset: 0x10
	public bool IsDisconnect; //Field offset: 0x18
	public long DisconnectedTs; //Field offset: 0x20

	public bool IsInitPacket
	{
		 get { } //Length: 27
	}

	public DisconnectInfoModel(ReceivedRequestsModel packetReceivedModel) { }

	public void Disconnect() { }

	public bool get_IsInitPacket() { }

	public bool GetHideEffect(double ts) { }

	public void SetTs(long ts) { }

}

