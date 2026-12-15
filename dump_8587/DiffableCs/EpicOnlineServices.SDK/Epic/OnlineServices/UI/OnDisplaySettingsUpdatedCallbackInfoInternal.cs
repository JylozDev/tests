namespace Epic.OnlineServices.UI;

internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private int m_IsVisible; //Field offset: 0x8
	private int m_IsExclusiveInput; //Field offset: 0xC

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnDisplaySettingsUpdatedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

