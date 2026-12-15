namespace Epic.OnlineServices.CustomInvites;

internal struct OnRequestToJoinAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinAcceptedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_TargetUserId; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnRequestToJoinAcceptedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

