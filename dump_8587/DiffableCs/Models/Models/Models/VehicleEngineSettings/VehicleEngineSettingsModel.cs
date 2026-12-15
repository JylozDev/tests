namespace Models.Models.VehicleEngineSettings;

public class VehicleEngineSettingsModel
{
	private readonly VehicleEngineDescription _description; //Field offset: 0x10
	private readonly VehicleEngineSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float MinNormalizedSpeedForHandling
	{
		 get { } //Length: 203
	}

	public long StartDuration
	{
		 get { } //Length: 202
	}

	public long StopDuration
	{
		 get { } //Length: 202
	}

	public VehicleEngineSettingsModel(VehicleEngineDescription description, VehicleEngineSettingsOverrideModel overrideModel) { }

	public float get_MinNormalizedSpeedForHandling() { }

	public long get_StartDuration() { }

	public long get_StopDuration() { }

}

