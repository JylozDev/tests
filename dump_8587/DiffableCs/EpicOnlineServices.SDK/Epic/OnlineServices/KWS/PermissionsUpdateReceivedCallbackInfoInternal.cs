namespace Epic.OnlineServices.KWS;

internal struct PermissionsUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PermissionsUpdateReceivedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_KWSUserId; //Field offset: 0x10
	private IntPtr m_DateOfBirth; //Field offset: 0x18
	private int m_IsMinor; //Field offset: 0x20
	private IntPtr m_ParentEmail; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out PermissionsUpdateReceivedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

