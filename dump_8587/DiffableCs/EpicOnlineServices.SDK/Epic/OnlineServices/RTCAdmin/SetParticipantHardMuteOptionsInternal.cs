namespace Epic.OnlineServices.RTCAdmin;

internal struct SetParticipantHardMuteOptionsInternal : ISettable<SetParticipantHardMuteOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_RoomName; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10
	private int m_Mute; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref SetParticipantHardMuteOptions other) { }

}

