namespace Epic.OnlineServices.CustomInvites;

internal struct SendCustomNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomNativeInviteRequestedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private ulong m_UiEventId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_TargetNativeAccountType; //Field offset: 0x18
	private IntPtr m_TargetUserNativeAccountId; //Field offset: 0x20
	private IntPtr m_InviteId; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out SendCustomNativeInviteRequestedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

