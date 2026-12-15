namespace Epic.OnlineServices.Connect;

internal struct AuthExpirationCallbackInfoInternal : ICallbackInfoInternal, IGettable<AuthExpirationCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out AuthExpirationCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

