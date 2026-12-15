namespace Epic.OnlineServices.KWS;

internal struct QueryPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPermissionsCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LocalUserId; //Field offset: 0x10
	private IntPtr m_KWSUserId; //Field offset: 0x18
	private IntPtr m_DateOfBirth; //Field offset: 0x20
	private int m_IsMinor; //Field offset: 0x28
	private IntPtr m_ParentEmail; //Field offset: 0x30

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryPermissionsCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

