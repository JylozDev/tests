namespace Epic.OnlineServices.RTC;

internal struct JoinRoomOptionsInternal : ISettable<JoinRoomOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ClientBaseUrl; //Field offset: 0x18
	private IntPtr m_ParticipantToken; //Field offset: 0x20
	private IntPtr m_ParticipantId; //Field offset: 0x28
	private JoinRoomFlags m_Flags; //Field offset: 0x30
	private int m_ManualAudioInputEnabled; //Field offset: 0x34
	private int m_ManualAudioOutputEnabled; //Field offset: 0x38

	public override void Dispose() { }

	public override void Set(ref JoinRoomOptions other) { }

}

