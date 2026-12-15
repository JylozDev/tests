namespace Game.Start;

public class GameConfigDto
{
	[CompilerGenerated]
	private List<String> <ServerUrls>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<String, List`1<String>> <Regions>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <MaintenanceWindow>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Dictionary<String, PlatformConfigDto> <Platforms>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <PrivacyPolicyUrl>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <GameSupportUrl>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <GameRulesUrl>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <StreamerSupportUrl>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private List<String> <SteamOpsUrls>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private List<String> <References>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <ReferencesHash>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Nullable<Boolean> <PerformanceMonitoring>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private string <ClientId>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <ClientSecret>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private List<String> <ProxyConfigUrls>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<Boolean> <DevMode>k__BackingField; //Field offset: 0x88

	[JsonPropertyName("client_id")]
	[JsonRequired]
	public string ClientId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("client_secret")]
	[JsonRequired]
	public string ClientSecret
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("dev_mode")]
	public Nullable<Boolean> DevMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonPropertyName("game_rules_url")]
	public string GameRulesUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("game_support_url")]
	[JsonRequired]
	public string GameSupportUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("maintenance_window")]
	[JsonRequired]
	public bool MaintenanceWindow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("performance_monitoring")]
	public Nullable<Boolean> PerformanceMonitoring
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonPropertyName("platforms")]
	[JsonRequired]
	public Dictionary<String, PlatformConfigDto> Platforms
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("authorization_privacy_policy_url")]
	[JsonRequired]
	public string PrivacyPolicyUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("proxy_config_urls")]
	public List<String> ProxyConfigUrls
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	[JsonPropertyName("references")]
	[JsonRequired]
	public List<String> References
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("references_hash")]
	[JsonRequired]
	public string ReferencesHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("regions")]
	[JsonRequired]
	public Dictionary<String, List`1<String>> Regions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("server_urls")]
	[JsonRequired]
	public List<String> ServerUrls
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("steam_ops_urls")]
	[JsonRequired]
	public List<String> SteamOpsUrls
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("streamer_support_url")]
	[JsonRequired]
	public string StreamerSupportUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GameConfigDto() { }

	[CompilerGenerated]
	public string get_ClientId() { }

	[CompilerGenerated]
	public string get_ClientSecret() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_DevMode() { }

	[CompilerGenerated]
	public string get_GameRulesUrl() { }

	[CompilerGenerated]
	public string get_GameSupportUrl() { }

	[CompilerGenerated]
	public bool get_MaintenanceWindow() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_PerformanceMonitoring() { }

	[CompilerGenerated]
	public Dictionary<String, PlatformConfigDto> get_Platforms() { }

	[CompilerGenerated]
	public string get_PrivacyPolicyUrl() { }

	[CompilerGenerated]
	public List<String> get_ProxyConfigUrls() { }

	[CompilerGenerated]
	public List<String> get_References() { }

	[CompilerGenerated]
	public string get_ReferencesHash() { }

	[CompilerGenerated]
	public Dictionary<String, List`1<String>> get_Regions() { }

	[CompilerGenerated]
	public List<String> get_ServerUrls() { }

	[CompilerGenerated]
	public List<String> get_SteamOpsUrls() { }

	[CompilerGenerated]
	public string get_StreamerSupportUrl() { }

	[CompilerGenerated]
	public void set_ClientId(string value) { }

	[CompilerGenerated]
	public void set_ClientSecret(string value) { }

	[CompilerGenerated]
	public void set_DevMode(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_GameRulesUrl(string value) { }

	[CompilerGenerated]
	public void set_GameSupportUrl(string value) { }

	[CompilerGenerated]
	public void set_MaintenanceWindow(bool value) { }

	[CompilerGenerated]
	public void set_PerformanceMonitoring(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Platforms(Dictionary<String, PlatformConfigDto> value) { }

	[CompilerGenerated]
	public void set_PrivacyPolicyUrl(string value) { }

	[CompilerGenerated]
	public void set_ProxyConfigUrls(List<String> value) { }

	[CompilerGenerated]
	public void set_References(List<String> value) { }

	[CompilerGenerated]
	public void set_ReferencesHash(string value) { }

	[CompilerGenerated]
	public void set_Regions(Dictionary<String, List`1<String>> value) { }

	[CompilerGenerated]
	public void set_ServerUrls(List<String> value) { }

	[CompilerGenerated]
	public void set_SteamOpsUrls(List<String> value) { }

	[CompilerGenerated]
	public void set_StreamerSupportUrl(string value) { }

}

