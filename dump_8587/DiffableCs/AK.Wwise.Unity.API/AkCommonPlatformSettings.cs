//Type is in global namespace

public abstract class AkCommonPlatformSettings : AkBasePlatformSettings
{

	public virtual AkCommunicationSettings AkCommunicationSettings
	{
		 get { } //Length: 300
	}

	public virtual AkInitializationSettings AkInitializationSettings
	{
		 get { } //Length: 967
	}

	public virtual AkSpatialAudioInitSettings AkSpatialAudioInitSettings
	{
		 get { } //Length: 300
	}

	public virtual InitializationSettings CallbackManagerInitializationSettings
	{
		 get { } //Length: 124
	}

	public virtual float defaultListenerScalingFactor
	{
		 get { } //Length: 43
	}

	public virtual string InitialLanguage
	{
		 get { } //Length: 42
	}

	public virtual bool IsAutoBankEnabled
	{
		 get { } //Length: 42
		 set { } //Length: 47
	}

	public virtual bool IsDecodedBankEnabled
	{
		 get { } //Length: 42
	}

	public virtual bool LoadBanksAsynchronously
	{
		 get { } //Length: 42
		 set { } //Length: 47
	}

	public virtual uint MemoryDebugLevel
	{
		 get { } //Length: 41
	}

	public virtual bool RenderDuringFocusLoss
	{
		 get { } //Length: 42
	}

	public virtual string SoundbankPath
	{
		 get { } //Length: 42
	}

	public virtual string SoundBankPersistentDataPath
	{
		 get { } //Length: 42
	}

	public virtual bool SuspendAudioDuringFocusLoss
	{
		 get { } //Length: 42
		 set { } //Length: 47
	}

	public virtual bool UseSubFoldersForGeneratedFiles
	{
		 get { } //Length: 42
	}

	protected AkCommonPlatformSettings() { }

	public virtual AkCommunicationSettings get_AkCommunicationSettings() { }

	public virtual AkInitializationSettings get_AkInitializationSettings() { }

	public virtual AkSpatialAudioInitSettings get_AkSpatialAudioInitSettings() { }

	public virtual InitializationSettings get_CallbackManagerInitializationSettings() { }

	public virtual float get_defaultListenerScalingFactor() { }

	public virtual string get_InitialLanguage() { }

	public virtual bool get_IsAutoBankEnabled() { }

	public virtual bool get_IsDecodedBankEnabled() { }

	public virtual bool get_LoadBanksAsynchronously() { }

	public virtual uint get_MemoryDebugLevel() { }

	public virtual bool get_RenderDuringFocusLoss() { }

	public virtual string get_SoundbankPath() { }

	public virtual string get_SoundBankPersistentDataPath() { }

	public virtual bool get_SuspendAudioDuringFocusLoss() { }

	public virtual bool get_UseSubFoldersForGeneratedFiles() { }

	protected abstract AkCommonAdvancedSettings GetAdvancedSettings() { }

	protected abstract AkCommonCommSettings GetCommsSettings() { }

	protected abstract AkCommonUserSettings GetUserSettings() { }

	public virtual void set_IsAutoBankEnabled(bool value) { }

	public virtual void set_LoadBanksAsynchronously(bool value) { }

	public virtual void set_SuspendAudioDuringFocusLoss(bool value) { }

}

