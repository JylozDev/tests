namespace Epic.OnlineServices.UI;

internal struct MemoryMonitorCallbackInfoInternal : ICallbackInfoInternal, IGettable<MemoryMonitorCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_SystemMemoryMonitorReport; //Field offset: 0x8

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out MemoryMonitorCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

