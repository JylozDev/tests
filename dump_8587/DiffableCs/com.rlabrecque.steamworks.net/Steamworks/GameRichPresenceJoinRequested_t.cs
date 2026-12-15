namespace Steamworks;

[CallbackIdentity(337)]
public struct GameRichPresenceJoinRequested_t
{
	public const int k_iCallback = 337; //Field offset: 0x0
	public CSteamID m_steamIDFriend; //Field offset: 0x0
	private Byte[] m_rgchConnect_; //Field offset: 0x8

	public string m_rgchConnect
	{
		 get { } //Length: 125
		 set { } //Length: 168
	}

	public string get_m_rgchConnect() { }

	public void set_m_rgchConnect(string value) { }

}

