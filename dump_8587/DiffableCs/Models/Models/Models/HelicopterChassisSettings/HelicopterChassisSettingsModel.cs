namespace Models.Models.HelicopterChassisSettings;

public class HelicopterChassisSettingsModel
{
	private readonly HelicopterChassisDescription _description; //Field offset: 0x10
	private readonly HelicopterChassisSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float FrictionAcceleration
	{
		 get { } //Length: 203
	}

	public HelicopterChassisSettingsModel(HelicopterChassisDescription description, HelicopterChassisSettingsOverrideModel overrideModel) { }

	public float get_FrictionAcceleration() { }

}

