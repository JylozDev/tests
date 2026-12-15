namespace Epic.OnlineServices.Lobby;

internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_UserId; //Field offset: 0x8
	private uint m_Platform; //Field offset: 0x10
	private int m_AllowsCrossplay; //Field offset: 0x14

	public override void Get(out LobbyDetailsMemberInfo other) { }

}

