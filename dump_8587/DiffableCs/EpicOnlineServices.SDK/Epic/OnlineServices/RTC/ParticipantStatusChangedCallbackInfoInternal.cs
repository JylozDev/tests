namespace Epic.OnlineServices.RTC;

internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_ParticipantId; //Field offset: 0x18
	private RTCParticipantStatus m_ParticipantStatus; //Field offset: 0x20
	private uint m_ParticipantMetadataCount; //Field offset: 0x24
	private IntPtr m_ParticipantMetadata; //Field offset: 0x28
	private int m_ParticipantInBlocklist; //Field offset: 0x30

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out ParticipantStatusChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

