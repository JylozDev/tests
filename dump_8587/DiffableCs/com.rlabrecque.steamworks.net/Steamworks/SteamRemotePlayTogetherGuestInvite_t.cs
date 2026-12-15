namespace Steamworks;

[CallbackIdentity(5703)]
public struct SteamRemotePlayTogetherGuestInvite_t
{
	public const int k_iCallback = 5703; //Field offset: 0x0
	private Byte[] m_szConnectURL_; //Field offset: 0x0

	public string m_szConnectURL
	{
		 get { } //Length: 125
		 set { } //Length: 168
	}

	public string get_m_szConnectURL() { }

	public void set_m_szConnectURL(string value) { }

}

