namespace Analytics.GameStart;

public class GameStartLoadBattleAnalyticsRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <SessionId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly GameStartStep <Step>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <BattleName>k__BackingField; //Field offset: 0x48

	[JsonPropertyName("battle_name")]
	public string BattleName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonPropertyName("is_error")]
	public bool IsError
	{
		 get { } //Length: 3
	}

	[JsonPropertyName("session_id")]
	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter`1<Analytics.GameStart.GameStartStep>))]
	[JsonPropertyName("step")]
	public GameStartStep Step
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[JsonPropertyName("device_id")]
	public string UserDeviceId
	{
		 get { } //Length: 7
	}

	public GameStartLoadBattleAnalyticsRequest(string sessionId, GameStartStep step, string battleName) { }

	[CompilerGenerated]
	public string get_BattleName() { }

	public bool get_IsError() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	[CompilerGenerated]
	public GameStartStep get_Step() { }

	public string get_UserDeviceId() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

