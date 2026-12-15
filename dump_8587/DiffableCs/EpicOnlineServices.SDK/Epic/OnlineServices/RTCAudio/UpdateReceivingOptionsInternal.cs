namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateReceivingOptionsInternal : ISettable<UpdateReceivingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ParticipantId; //Field offset: 0x18
	private int m_AudioEnabled; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref UpdateReceivingOptions other) { }

}

