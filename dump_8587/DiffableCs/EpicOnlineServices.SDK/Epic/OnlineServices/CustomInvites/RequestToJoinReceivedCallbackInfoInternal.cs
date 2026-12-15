namespace Epic.OnlineServices.CustomInvites;

internal struct RequestToJoinReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_FromUserId; //Field offset: 0x8
	private IntPtr m_ToUserId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out RequestToJoinReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

