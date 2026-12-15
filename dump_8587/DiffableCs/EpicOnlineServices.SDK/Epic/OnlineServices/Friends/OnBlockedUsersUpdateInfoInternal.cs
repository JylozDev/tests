namespace Epic.OnlineServices.Friends;

internal struct OnBlockedUsersUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnBlockedUsersUpdateInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10
	private int m_Blocked; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnBlockedUsersUpdateInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

