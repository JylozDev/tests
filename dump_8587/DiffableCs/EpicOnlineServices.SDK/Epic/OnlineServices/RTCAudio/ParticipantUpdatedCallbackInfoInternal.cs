namespace Epic.OnlineServices.RTCAudio;

internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ParticipantId; //Field offset: 0x18
	private int m_Speaking; //Field offset: 0x20
	private RTCAudioStatus m_AudioStatus; //Field offset: 0x24

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out ParticipantUpdatedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

