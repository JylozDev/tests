namespace Epic.OnlineServices.Friends;

internal struct OnFriendsUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnFriendsUpdateInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_TargetUserId; //Field offset: 0x10
	private FriendsStatus m_PreviousStatus; //Field offset: 0x18
	private FriendsStatus m_CurrentStatus; //Field offset: 0x1C

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnFriendsUpdateInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

