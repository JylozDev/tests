//Type is in global namespace

public class AkSoundEngineController
{
	private static AkSoundEngineController ms_Instance; //Field offset: 0x0

	public static AkSoundEngineController Instance
	{
		 get { } //Length: 141
	}

	private AkSoundEngineController() { }

	private void ActivateAudio(bool activate, bool renderAnyway = false) { }

	protected virtual void Finalize() { }

	public static AkSoundEngineController get_Instance() { }

	private AkWwiseAddressablesInitializationSettings GetInitSettingsInstance() { }

	public void Init(AkInitializer akInitializer) { }

	public void LateUpdate() { }

	public void OnApplicationFocus(bool focus) { }

	public void OnApplicationPause(bool pauseStatus) { }

	public void OnDisable() { }

	public void Terminate() { }

}

