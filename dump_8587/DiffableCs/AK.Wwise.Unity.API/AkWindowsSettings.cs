//Type is in global namespace

public class AkWindowsSettings : PlatformSettings
{
	internal class PlatformAdvancedSettings : AkCommonAdvancedSettings
	{
		[Tooltip("Maximum number of System Audio Objects to reserve. Other processes will not be able to use them. Default is 128.")]
		public uint MaxSystemAudioObjects; //Field offset: 0x78

		public PlatformAdvancedSettings() { }

		public virtual void CopyTo(AkPlatformInitSettings settings) { }

	}

	[HideInInspector]
	public AkCommonUserSettings UserSettings; //Field offset: 0x30
	[HideInInspector]
	public PlatformAdvancedSettings AdvancedSettings; //Field offset: 0x38
	[HideInInspector]
	public AkCommonCommSettings CommsSettings; //Field offset: 0x40

	public AkWindowsSettings() { }

	protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

	protected virtual AkCommonCommSettings GetCommsSettings() { }

	protected virtual AkCommonUserSettings GetUserSettings() { }

}

