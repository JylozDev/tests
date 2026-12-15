namespace Epic.OnlineServices.KWS;

internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_CountryCode; //Field offset: 0x10
	private uint m_AgeOfConsent; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out QueryAgeGateCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

