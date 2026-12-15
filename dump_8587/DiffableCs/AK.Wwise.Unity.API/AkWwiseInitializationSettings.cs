//Type is in global namespace

public class AkWwiseInitializationSettings : AkCommonPlatformSettings
{
	internal class CommonPlatformSettings : PlatformSettings
	{
		[HideInInspector]
		public AkCommonUserSettings UserSettings; //Field offset: 0x30
		[HideInInspector]
		public AkCommonAdvancedSettings AdvancedSettings; //Field offset: 0x38
		[HideInInspector]
		public AkCommonCommSettings CommsSettings; //Field offset: 0x40

		public CommonPlatformSettings() { }

		protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

		protected virtual AkCommonCommSettings GetCommsSettings() { }

		protected virtual AkCommonUserSettings GetUserSettings() { }

	}

	internal abstract class PlatformSettings : AkCommonPlatformSettings
	{
		[HideInInspector]
		[SerializeField]
		private List<String> IgnorePropertyNameList; //Field offset: 0x18
		[HideInInspector]
		[SerializeField]
		private List<String> GlobalPropertyNameList; //Field offset: 0x20
		private HashSet<String> _GlobalPropertyHashSet; //Field offset: 0x28

		public HashSet<String> GlobalPropertyHashSet
		{
			 get { } //Length: 139
			 set { } //Length: 13
		}

		protected PlatformSettings() { }

		public HashSet<String> get_GlobalPropertyHashSet() { }

		public void IgnorePropertyValue(string propertyPath) { }

		public bool IsPropertyIgnored(string propertyPath) { }

		private bool IsUsingGlobalPropertyValue(string propertyPath) { }

		public void set_GlobalPropertyHashSet(HashSet<String> value) { }

		public void SetGlobalPropertyValues(IEnumerable enumerable) { }

		public void SetUseGlobalPropertyValue(string propertyPath, bool use) { }

	}

	private static readonly String[] AllGlobalValues; //Field offset: 0x0
	private static AkWwiseInitializationSettings m_Instance; //Field offset: 0x8
	private static AkBasePlatformSettings m_ActivePlatformSettings; //Field offset: 0x10
	[HideInInspector]
	public List<String> PlatformSettingsNameList; //Field offset: 0x18
	[HideInInspector]
	public List<PlatformSettings> PlatformSettingsList; //Field offset: 0x20
	[HideInInspector]
	public List<String> InvalidReferencePlatforms; //Field offset: 0x28
	[HideInInspector]
	public AkCommonUserSettings UserSettings; //Field offset: 0x30
	[HideInInspector]
	public AkCommonAdvancedSettings AdvancedSettings; //Field offset: 0x38
	[HideInInspector]
	public AkCommonCommSettings CommsSettings; //Field offset: 0x40

	public static AkBasePlatformSettings ActivePlatformSettings
	{
		 get { } //Length: 674
	}

	public int Count
	{
		 get { } //Length: 60
	}

	public static AkWwiseInitializationSettings Instance
	{
		 get { } //Length: 266
	}

	public bool IsValid
	{
		 get { } //Length: 87
	}

	private static AkWwiseInitializationSettings() { }

	public AkWwiseInitializationSettings() { }

	public static AkBasePlatformSettings get_ActivePlatformSettings() { }

	public int get_Count() { }

	public static AkWwiseInitializationSettings get_Instance() { }

	public bool get_IsValid() { }

	protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

	public static List<PlatformSettings> GetAllPlatformSettings() { }

	protected virtual AkCommonCommSettings GetCommsSettings() { }

	private static AkBasePlatformSettings GetPlatformSettings(string platformName) { }

	protected virtual AkCommonUserSettings GetUserSettings() { }

	private void OnEnable() { }

	public void ResetSoundEngine(bool _) { }

}

