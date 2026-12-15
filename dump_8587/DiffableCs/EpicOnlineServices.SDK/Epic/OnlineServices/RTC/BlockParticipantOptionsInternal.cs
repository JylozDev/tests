namespace Epic.OnlineServices.RTC;

internal struct BlockParticipantOptionsInternal : ISettable<BlockParticipantOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ParticipantId; //Field offset: 0x18
	private int m_Blocked; //Field offset: 0x20

	public override void Dispose() { }

	public override void Set(ref BlockParticipantOptions other) { }

}

