namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateParticipantVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParticipantVolumeCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_RoomName; //Field offset: 0x18
	private IntPtr m_ParticipantId; //Field offset: 0x20
	private float m_Volume; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out UpdateParticipantVolumeCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

