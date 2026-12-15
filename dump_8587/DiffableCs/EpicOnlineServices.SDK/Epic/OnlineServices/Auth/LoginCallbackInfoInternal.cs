namespace Epic.OnlineServices.Auth;

internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_PinGrantInfo; //Field offset: 0x18
	private IntPtr m_ContinuanceToken; //Field offset: 0x20
	private IntPtr m_AccountFeatureRestrictedInfo_DEPRECATED; //Field offset: 0x28
	private IntPtr m_SelectedAccountId_DEPRECATED; //Field offset: 0x30

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out LoginCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

