namespace Epic.OnlineServices.UI;

internal struct OnScreenKeyboardRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnScreenKeyboardRequestedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private OnScreenKeyboardType m_Type; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnScreenKeyboardRequestedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

