namespace Epic.OnlineServices.Mods;

internal struct EnumerateModsCallbackInfoInternal : ICallbackInfoInternal, IGettable<EnumerateModsCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private IntPtr m_ClientData; //Field offset: 0x10
	private ModEnumerationType m_Type; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out EnumerateModsCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

