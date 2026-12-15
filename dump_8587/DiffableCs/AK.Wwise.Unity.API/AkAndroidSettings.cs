//Type is in global namespace

public class AkAndroidSettings : PlatformSettings
{
	internal class PlatformAdvancedSettings : AkCommonAdvancedSettings
	{
		internal enum AudioAPI : int
		{
			AndroidAudio = 1,
			OpenSL_ES = 2,
		}

		internal enum AudioPath : int
		{
			Legacy = 0,
			LowLatency = 1,
			Exclusive = 2,
		}

		internal enum SpatializerAPI : int
		{
			DolbyAtmos = 256,
			AndroidSpatializer = 512,
		}

		[AkEnumFlag(typeof(AudioAPI))]
		[Tooltip("Main audio API to allow using for audio output. Leave set to \"Everything\" to let the sink decide the best audio API for the device.")]
		public AudioAPI m_AudioAPI; //Field offset: 0x78
		[AkEnumFlag(typeof(SpatializerAPI))]
		[Tooltip("Spatializer API to allow using for 3D audio support. Note that Android Spatializer has noticeable latency issues. Disabling all spatializer APIs will effectively disable 3D audio.")]
		public SpatializerAPI m_SpatializerAPI; //Field offset: 0x7C
		[Tooltip("Which audio path to use. Legacy gives best compatibility with the widest range of devices but noticeably high latency. Exclusive has best latency but has several drawbacks and bad compatibility. LowLatency is a good balance between the two.")]
		public AudioPath m_AudioPath; //Field offset: 0x80
		[Tooltip("Enable system-level verbose logging for the Wwise sink. Useful for troubleshooting audio output problems on some devices.")]
		public bool m_VerboseSink; //Field offset: 0x84

		public PlatformAdvancedSettings() { }

		public virtual void CopyTo(AkPlatformInitSettings settings) { }

	}

	[HideInInspector]
	public AkCommonUserSettings UserSettings; //Field offset: 0x30
	[HideInInspector]
	public PlatformAdvancedSettings AdvancedSettings; //Field offset: 0x38
	[HideInInspector]
	public AkCommonCommSettings CommsSettings; //Field offset: 0x40

	public AkAndroidSettings() { }

	protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

	protected virtual AkCommonCommSettings GetCommsSettings() { }

	protected virtual AkCommonUserSettings GetUserSettings() { }

}

