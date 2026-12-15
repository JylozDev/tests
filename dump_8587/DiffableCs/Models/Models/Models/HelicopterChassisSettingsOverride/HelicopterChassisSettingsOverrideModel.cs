namespace Models.Models.HelicopterChassisSettingsOverride;

public class HelicopterChassisSettingsOverrideModel
{
	private readonly HelicopterChassisSettingsOverrideData _data; //Field offset: 0x10

	public float FrictionAcceleration
	{
		 get { } //Length: 79
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public HelicopterChassisSettingsOverrideModel(HelicopterChassisSettingsOverrideData data) { }

	public float get_FrictionAcceleration() { }

	public bool get_OverrideEnabled() { }

	public void SetOverrideData(float frictionAcceleration) { }

}

