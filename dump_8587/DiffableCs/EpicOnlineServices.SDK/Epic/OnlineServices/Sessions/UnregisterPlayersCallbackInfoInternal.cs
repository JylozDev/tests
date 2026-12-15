namespace Epic.OnlineServices.Sessions;

internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_UnregisteredPlayers; //Field offset: 0x10
	private uint m_UnregisteredPlayersCount; //Field offset: 0x18

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out UnregisterPlayersCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

