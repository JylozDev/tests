namespace Network.Config;

public class GameConfig
{
	public List<String> ServerUrls; //Field offset: 0x10
	public IReadOnlyDictionary<String, IReadOnlyList`1<String>> RegionUrls; //Field offset: 0x18
	public bool IsMaintenance; //Field offset: 0x20
	public int MinBuildNumber; //Field offset: 0x24
	public string PrivacyPolicyUrl; //Field offset: 0x28
	public string GameSupportUrl; //Field offset: 0x30
	public string GameRulesUrl; //Field offset: 0x38
	public string StreamerSupportUrl; //Field offset: 0x40
	public List<String> SteamOpsUrls; //Field offset: 0x48
	public List<String> ReferencesUrls; //Field offset: 0x50
	public string ReferencesHash; //Field offset: 0x58
	public bool PerformanceMonitoring; //Field offset: 0x60
	public EosConfig EosConfig; //Field offset: 0x68
	public List<String> ProxyConfigUrls; //Field offset: 0x70
	public bool DevMode; //Field offset: 0x78

	public GameConfig() { }

}

