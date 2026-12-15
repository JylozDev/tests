namespace Analytics.Network;

public class UdpNetworkConnectErrorAnalyticsRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <SessionId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Address>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsProxy>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <ConnectionId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <Error>k__BackingField; //Field offset: 0x58

	[JsonPropertyName("address")]
	public string Address
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("connection_id")]
	public string ConnectionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("error")]
	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("is_proxy")]
	public bool IsProxy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("session_id")]
	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("device_id")]
	public string UserDeviceId
	{
		 get { } //Length: 7
	}

	public UdpNetworkConnectErrorAnalyticsRequest(string sessionId, string address, bool isProxy, string connectionId, string error) { }

	[CompilerGenerated]
	public string get_Address() { }

	[CompilerGenerated]
	public string get_ConnectionId() { }

	[CompilerGenerated]
	public string get_Error() { }

	[CompilerGenerated]
	public bool get_IsProxy() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	public string get_UserDeviceId() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

