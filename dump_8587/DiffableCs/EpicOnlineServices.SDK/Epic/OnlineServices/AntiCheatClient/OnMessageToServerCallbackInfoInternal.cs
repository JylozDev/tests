namespace Epic.OnlineServices.AntiCheatClient;

internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_MessageData; //Field offset: 0x8
	private uint m_MessageDataSizeBytes; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnMessageToServerCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

