//Type is in global namespace

public class AkiOSSettings : PlatformSettings
{
	internal class PlatformAdvancedSettings : AkCommonAdvancedSettings
	{
		internal enum Category : int
		{
			Ambient = 0,
			SoloAmbient = 1,
			PlayAndRecord = 2,
			Playback = 3,
		}

		internal enum CategoryOptions : int
		{
			MixWithOthers = 1,
			DuckOthers = 2,
			AllowBluetooth = 4,
			DefaultToSpeaker = 8,
			AllowBluetoothA2DP = 32,
		}

		internal enum Mode : int
		{
			Default = 0,
			VoiceChat = 1,
			GameChat = 2,
			VideoRecording = 3,
			Measurement = 4,
			MoviePlayback = 5,
			VideoChat = 6,
		}

		internal enum RouteSharingPolicy : int
		{
			Default = 0,
			LongFormAudio = 1,
			LongFormVideo = 3,
		}

		[Tooltip("The IDs of the iOS audio session categories, useful for defining app-level audio behaviours such as inter-app audio mixing policies and audio routing behaviours.These IDs are functionally equivalent to the corresponding constants defined by the iOS audio session service back-end (AVAudioSession). Refer to Xcode documentation for details on the audio session categories.")]
		public Category m_AudioSessionCategory; //Field offset: 0x78
		[AkEnumFlag(typeof(CategoryOptions))]
		[Tooltip("The IDs of the iOS audio session category options, used for customizing the audio session category features. These IDs are functionally equivalent to the corresponding constants defined by the iOS audio session service back-end (AVAudioSession). Refer to Xcode documentation for details on the audio session category options.")]
		public CategoryOptions m_AudioSessionCategoryOptions; //Field offset: 0x7C
		[Tooltip("The IDs of the iOS audio session modes, used for customizing the audio session for typical app types. These IDs are functionally equivalent to the corresponding constants defined by the iOS audio session service back-end (AVAudioSession). Refer to Xcode documentation for details on the audio session category options.")]
		public Mode m_AudioSessionMode; //Field offset: 0x80
		[Tooltip("Determines which audio routes are permitted for the audio session controlled by Wwise. These policies only apply for the \"Playback\" audio session category. These IDs are funtionally equivalent to the corresponding constants defined by the iOS audio session service backend (AVAudioSession). Refer to Xcode documentation for details on the audio session route-sharing policies.")]
		public RouteSharingPolicy m_AudioSessionRouteSharingPolicy; //Field offset: 0x84
		[Tooltip("Number of Apple Spatial Audio point sources to allocate for 3D audio use (each point source is a system audio object).")]
		public uint NumSpatialAudioPointSources; //Field offset: 0x88
		[Tooltip("Print debug information related to audio device initialization in the system log.")]
		public bool VerboseSystemOutput; //Field offset: 0x8C

		public PlatformAdvancedSettings() { }

		public virtual void CopyTo(AkPlatformInitSettings settings) { }

	}

	[HideInInspector]
	public AkCommonUserSettings UserSettings; //Field offset: 0x30
	[HideInInspector]
	public PlatformAdvancedSettings AdvancedSettings; //Field offset: 0x38
	[HideInInspector]
	public AkCommonCommSettings CommsSettings; //Field offset: 0x40

	public AkiOSSettings() { }

	protected virtual AkCommonAdvancedSettings GetAdvancedSettings() { }

	protected virtual AkCommonCommSettings GetCommsSettings() { }

	protected virtual AkCommonUserSettings GetUserSettings() { }

}

