namespace Epic.OnlineServices.Lobby;

internal struct PromoteMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<PromoteMemberCallbackInfo>
{
	private Result m_ResultCode; //Field offset: 0x0
	private IntPtr m_ClientData; //Field offset: 0x8
	private IntPtr m_LobbyId; //Field offset: 0x10

	public override IntPtr ClientDataPointer
	{
		 get { } //Length: 5
	}

	public override void Get(out PromoteMemberCallbackInfo other) { }

	public override IntPtr get_ClientDataPointer() { }

}

