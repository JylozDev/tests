namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateReceivingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_RoomName; //Field offset: 0x18
	private IntPtr m_ParticipantId; //Field offset: 0x20
	private int m_AudioEnabled; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out UpdateReceivingCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

