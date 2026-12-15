namespace Models.Models.VehicleEngineSettingsOverride;

public class VehicleEngineSettingsOverrideModel
{
	private readonly VehicleEngineSettingsOverrideData _data; //Field offset: 0x10

	public float MinNormalizedSpeedForHandling
	{
		 get { } //Length: 79
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public long StartDuration
	{
		 get { } //Length: 79
	}

	public long StopDuration
	{
		 get { } //Length: 79
	}

	public VehicleEngineSettingsOverrideModel(VehicleEngineSettingsOverrideData data) { }

	public float get_MinNormalizedSpeedForHandling() { }

	public bool get_OverrideEnabled() { }

	public long get_StartDuration() { }

	public long get_StopDuration() { }

	public void SetOverrideData(long startDuration, long stopDuration, float minNormalizedSpeedForHandling) { }

}

