namespace Epic.OnlineServices.UserInfo;

internal struct QueryUserInfoByDisplayNameCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByDisplayNameCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetUserId; //Field offset: 0x18
	private IntPtr m_DisplayName; //Field offset: 0x20

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryUserInfoByDisplayNameCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

