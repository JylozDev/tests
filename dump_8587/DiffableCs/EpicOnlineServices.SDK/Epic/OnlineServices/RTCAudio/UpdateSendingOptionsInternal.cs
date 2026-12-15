namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateSendingOptionsInternal : ISettable<UpdateSendingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private RTCAudioStatus m_AudioStatus; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref UpdateSendingOptions other) { }

}

