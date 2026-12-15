//Type is in global namespace

public class AkMacSettings : PlatformSettings
{
	internal class PlatformAdvancedSettings : AkCommonAdvancedSettings
	{
		[Tooltip("Number of Apple Spatial Audio point sources to allocate for 3D audio use (each point source is a system audio object).")]
		public uint NumSpatialAudioPointSources; //Field offset: 0x78
		[Tooltip("Print debug information related to audio device initialization in the system log.")]
		public bool VerboseSystemOutput; //Field offset: 0x7C

		public PlatformAdvancedSettings() { }

		public virtual void CopyTo(AkPlatformInitSettings settings) { }

	}

	[HideInInspector]
	public AkCommonUserSettings UserSettings; //Field offset: 0x30
	[HideInInspector]
	public PlatformAdvancedSettings AdvancedSettings; //Field offset: 0x38
	[HideInInspector]
	public AkCommonCommSettings CommsSettings; //Field offset: 0x40

	public AkMacSettings() { }

	protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

	protected virtual AkCommonCommSettings GetCommsSettings() { }

	protected virtual AkCommonUserSettings GetUserSettings() { }

}

