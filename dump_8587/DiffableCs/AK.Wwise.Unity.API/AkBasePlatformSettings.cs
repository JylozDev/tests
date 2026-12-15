//Type is in global namespace

public class AkBasePlatformSettings : ScriptableObject
{

	public override AkCommunicationSettings AkCommunicationSettings
	{
		 get { } //Length: 229
	}

	public override AkInitializationSettings AkInitializationSettings
	{
		 get { } //Length: 68
	}

	public override AkSpatialAudioInitSettings AkSpatialAudioInitSettings
	{
		 get { } //Length: 229
	}

	public override InitializationSettings CallbackManagerInitializationSettings
	{
		 get { } //Length: 72
	}

	public override float defaultListenerScalingFactor
	{
		 get { } //Length: 9
	}

	public override string InitialLanguage
	{
		 get { } //Length: 44
	}

	public override bool IsAutoBankEnabled
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override bool IsDecodedBankEnabled
	{
		 get { } //Length: 3
	}

	public override bool LoadBanksAsynchronously
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override uint MemoryDebugLevel
	{
		 get { } //Length: 3
	}

	public override bool RenderDuringFocusLoss
	{
		 get { } //Length: 3
	}

	public override string SoundbankPath
	{
		 get { } //Length: 79
	}

	public override string SoundBankPersistentDataPath
	{
		 get { } //Length: 3
	}

	public override bool SuspendAudioDuringFocusLoss
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public override bool UseSubFoldersForGeneratedFiles
	{
		 get { } //Length: 3
	}

	public AkBasePlatformSettings() { }

	public override AkCommunicationSettings get_AkCommunicationSettings() { }

	public override AkInitializationSettings get_AkInitializationSettings() { }

	public override AkSpatialAudioInitSettings get_AkSpatialAudioInitSettings() { }

	public override InitializationSettings get_CallbackManagerInitializationSettings() { }

	public override float get_defaultListenerScalingFactor() { }

	public override string get_InitialLanguage() { }

	public override bool get_IsAutoBankEnabled() { }

	public override bool get_IsDecodedBankEnabled() { }

	public override bool get_LoadBanksAsynchronously() { }

	public override uint get_MemoryDebugLevel() { }

	public override bool get_RenderDuringFocusLoss() { }

	public override string get_SoundbankPath() { }

	public override string get_SoundBankPersistentDataPath() { }

	public override bool get_SuspendAudioDuringFocusLoss() { }

	public override bool get_UseSubFoldersForGeneratedFiles() { }

	public override void set_IsAutoBankEnabled(bool value) { }

	public override void set_LoadBanksAsynchronously(bool value) { }

	public override void set_SuspendAudioDuringFocusLoss(bool value) { }

}

