namespace ClientCore.Time.TimeUpdateEventsModel;

public struct TimeUpdateData
{
	public long ServerRealTs; //Field offset: 0x0
	public long TickIndex; //Field offset: 0x8
	public long ClientReceiveTs; //Field offset: 0x10

}

