namespace Epic.OnlineServices.Sessions;

internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_SessionName; //Field offset: 0x10
	private IntPtr m_SessionId; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out UpdateSessionCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

