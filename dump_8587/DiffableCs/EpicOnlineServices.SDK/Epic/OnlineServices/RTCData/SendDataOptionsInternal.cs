namespace Epic.OnlineServices.RTCData;

internal struct SendDataOptionsInternal : ISettable<SendDataOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private uint m_DataLengthBytes; //Field offset: 0x18
	private IntPtr m_Data; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref SendDataOptions other) { }

}

