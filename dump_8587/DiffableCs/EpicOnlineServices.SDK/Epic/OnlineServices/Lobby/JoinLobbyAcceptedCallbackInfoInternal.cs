namespace Epic.OnlineServices.Lobby;

internal struct JoinLobbyAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyAcceptedCallbackInfo>
{
	private IntPtr m_ClientData; //Field offset: 0x0
	private IntPtr m_LocalUserId; //Field offset: 0x8
	private ulong m_UiEventId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 4
	}

	public override void Get(out JoinLobbyAcceptedCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

