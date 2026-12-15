namespace Game.ClientBuildInspector;

public static class ClientBuildInspectorReportExtensions
{
	private static readonly bool _isEncryptionEnabled; //Field offset: 0x0
	private const string _directoryName = "ClientBuildInspector"; //Field offset: 0x0
	private const string _plainExtension = "txt"; //Field offset: 0x0
	private const string _encryptedExtension = "cbi"; //Field offset: 0x0
	private const string _privateKeyPathPrefsKey = "ClientBuildInspector.PrivateKeyPath"; //Field offset: 0x0
	private static Options _options; //Field offset: 0x8

	public static string DirectoryPath
	{
		 get { } //Length: 133
	}

	private static ClientBuildInspectorReportExtensions() { }

	public static string get_DirectoryPath() { }

	[Conditional("UNITY_EDITOR")]
	public static void Init(Options options) { }

	public static void Save(string report, string publicKeyXml) { }

}

