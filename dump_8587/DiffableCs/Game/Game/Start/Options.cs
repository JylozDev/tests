namespace Game.Start;

public class Options : ScriptableObject
{
	[Header("Remote server")]
	[SerializeField]
	public bool UseRemoteServer; //Field offset: 0x18
	[SerializeField]
	public bool UseLocalConfigUrl; //Field offset: 0x19
	[SerializeField]
	public List<String> ConfigUrls; //Field offset: 0x20
	[Header("Stats")]
	[SerializeField]
	public bool UseFrameStatistic; //Field offset: 0x28
	[Header("Storage")]
	[SerializeField]
	public string GameSettingsFileName; //Field offset: 0x30
	[SerializeField]
	public string PlayerPrefsFileName; //Field offset: 0x38
	[Header("Deploy")]
	[SerializeField]
	public int BuildNumber; //Field offset: 0x40
	[SerializeField]
	public string Environment; //Field offset: 0x48
	[Header("Authorization")]
	[SerializeField]
	public bool UseMultipleAuthorizationSetups; //Field offset: 0x50
	[SerializeField]
	public AuthorizationSetup SingleSetup; //Field offset: 0x58
	[SerializeField]
	public AuthorizationSetup[] MultipleSetup; //Field offset: 0x60
	[SerializeField]
	public SymbolicLinkFolders FoldersAsset; //Field offset: 0x68
	[Header("Analytics")]
	[SerializeField]
	public String[] FluentAddresses; //Field offset: 0x70
	[SerializeField]
	public string FluentToken; //Field offset: 0x78
	[SerializeField]
	[Space]
	public string DevToDevToken; //Field offset: 0x80
	[SerializeField]
	[Space]
	[TextArea]
	public string ClientBuildInspectorPublicKey; //Field offset: 0x88
	[Header("AppsFlyer")]
	[SerializeField]
	public bool Sandbox; //Field offset: 0x90
	[Header("Epic Online Services")]
	[SerializeField]
	public EosOptions EosOptions; //Field offset: 0x98

	public bool HasDevToDev
	{
		 get { } //Length: 25
	}

	public bool HasFluent
	{
		 get { } //Length: 50
	}

	public Options() { }

	public bool get_HasDevToDev() { }

	public bool get_HasFluent() { }

}

