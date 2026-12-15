namespace Utils.LightProbesManager;

public class LightProbesManager : LightProbesManagerBase
{
	private bool _cameraWasDisabled; //Field offset: 0xE0

	protected virtual CameraPlanes CameraPlanes
	{
		 get { } //Length: 5
	}

	protected virtual LightProbesManagerData Data
	{
		 get { } //Length: 5
	}

	protected virtual LightProbesManagerDataCustomLightProbes DataCustomLightProbes
	{
		 get { } //Length: 5
	}

	public LightProbesManager() { }

	protected virtual CameraPlanes get_CameraPlanes() { }

	protected virtual LightProbesManagerData get_Data() { }

	protected virtual LightProbesManagerDataCustomLightProbes get_DataCustomLightProbes() { }

	protected virtual bool MaterialSettingsDebugSupport() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetForceAmbientProbe() { }

	public void SetData(OrientedBoundingBoxData[] roomsObBsDatas) { }

}

