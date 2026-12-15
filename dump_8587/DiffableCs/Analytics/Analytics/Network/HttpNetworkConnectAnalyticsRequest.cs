namespace Analytics.Network;

public class HttpNetworkConnectAnalyticsRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <SessionId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Address>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <ConnectionId>k__BackingField; //Field offset: 0x48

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

	public HttpNetworkConnectAnalyticsRequest(string sessionId, string address, string connectionId) { }

	[CompilerGenerated]
	public string get_Address() { }

	[CompilerGenerated]
	public string get_ConnectionId() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	public string get_UserDeviceId() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

