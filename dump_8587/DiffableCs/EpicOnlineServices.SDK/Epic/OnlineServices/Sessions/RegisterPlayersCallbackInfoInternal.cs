namespace Epic.OnlineServices.Sessions;

internal struct RegisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<RegisterPlayersCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_RegisteredPlayers; //Field offset: 0x10
	private uint m_RegisteredPlayersCount; //Field offset: 0x18
	private IntPtr m_SanctionedPlayers; //Field offset: 0x20
	private uint m_SanctionedPlayersCount; //Field offset: 0x28

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out RegisterPlayersCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

