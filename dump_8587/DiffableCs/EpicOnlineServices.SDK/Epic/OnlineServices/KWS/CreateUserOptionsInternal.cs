namespace Epic.OnlineServices.KWS;

internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_DateOfBirth; //Field offset: 0x10
	private IntPtr m_ParentEmail; //Field offset: 0x18

	public override void Dispose() { }

	public override void Set(ref CreateUserOptions other) { }

}

