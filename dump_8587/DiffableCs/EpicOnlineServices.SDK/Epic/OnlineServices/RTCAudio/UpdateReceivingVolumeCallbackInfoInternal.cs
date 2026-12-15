namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateReceivingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingVolumeCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_RoomName; //Field offset: 0x18
	private float m_Volume; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out UpdateReceivingVolumeCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

