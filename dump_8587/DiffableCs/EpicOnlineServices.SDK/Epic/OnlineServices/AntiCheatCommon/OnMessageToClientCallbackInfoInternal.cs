namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnMessageToClientCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToClientCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_ClientHandle; //Field offset: 0x8
	private IntPtr m_MessageData; //Field offset: 0x10
	private uint m_MessageDataSizeBytes; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out OnMessageToClientCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

