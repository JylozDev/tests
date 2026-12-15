namespace Epic.OnlineServices.RTCAudio;

internal struct AudioInputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioInputStateCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10
	private RTCAudioInputStatus m_Status; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out AudioInputStateCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

