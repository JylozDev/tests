namespace Epic.OnlineServices.CustomInvites;

internal struct RequestToJoinResponseReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinResponseReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_FromUserId; //Field offset: 0x8
	private IntPtr m_ToUserId; //Field offset: 0x10
	private RequestToJoinResponse m_Response; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out RequestToJoinResponseReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

