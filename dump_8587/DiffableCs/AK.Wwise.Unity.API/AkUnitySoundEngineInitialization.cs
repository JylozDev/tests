//Type is in global namespace

public class AkUnitySoundEngineInitialization
{
	protected static AkUnitySoundEngineInitialization m_Instance; //Field offset: 0x0
	public Action initializationDelegate; //Field offset: 0x10
	public Action reInitializationDelegate; //Field offset: 0x18
	public Action terminationDelegate; //Field offset: 0x20

	public static AkUnitySoundEngineInitialization Instance
	{
		 get { } //Length: 141
	}

	public AkUnitySoundEngineInitialization() { }

	protected override void ClearBanks() { }

	public static AkUnitySoundEngineInitialization get_Instance() { }

	public bool InitializeSoundEngine() { }

	protected override void LoadInitBank() { }

	protected override void ResetBanks() { }

	public bool ResetSoundEngine(bool isInPlayMode) { }

	public void ResetSoundEngine() { }

	public bool ShouldKeepSoundEngineEnabled() { }

	public void TerminateSoundEngine() { }

	private void TerminateSoundEngine(bool forceReset) { }

}

