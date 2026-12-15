namespace Epic.OnlineServices.RTCAudio;

internal struct AudioBeforeRenderCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeRenderCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private IntPtr m_Buffer; //Field offset: 0x18
	private IntPtr m_ParticipantId; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out AudioBeforeRenderCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

