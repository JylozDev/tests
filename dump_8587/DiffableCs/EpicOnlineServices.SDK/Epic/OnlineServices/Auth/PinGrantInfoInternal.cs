namespace Epic.OnlineServices.Auth;

internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserCode; //Field offset: 0x8
	private IntPtr m_VerificationURI; //Field offset: 0x10
	private int m_ExpiresIn; //Field offset: 0x18
	private IntPtr m_VerificationURIComplete; //Field offset: 0x20

	public override void Get(out PinGrantInfo other) { }

}

