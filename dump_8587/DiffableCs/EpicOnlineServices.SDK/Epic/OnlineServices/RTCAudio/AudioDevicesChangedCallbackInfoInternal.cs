namespace Epic.OnlineServices.RTCAudio;

internal struct AudioDevicesChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioDevicesChangedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out AudioDevicesChangedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

