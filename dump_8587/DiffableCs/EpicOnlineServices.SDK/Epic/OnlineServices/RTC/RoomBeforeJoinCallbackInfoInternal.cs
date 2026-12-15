namespace Epic.OnlineServices.RTC;

internal struct RoomBeforeJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RoomBeforeJoinCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_RoomName; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out RoomBeforeJoinCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

