namespace Models.Models.VehicleSuspensionSettingsOverride;

public class VehicleSuspensionSettingsOverrideModel
{
	private readonly VehicleSuspensionSettingsOverrideData _data; //Field offset: 0x10

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public float SuspensionLowerLimit
	{
		 get { } //Length: 79
	}

	public float SuspensionRestLength
	{
		 get { } //Length: 79
	}

	public float SuspensionSpringDamperCompressionPercent
	{
		 get { } //Length: 79
	}

	public float SuspensionSpringDamperReboundPercent
	{
		 get { } //Length: 79
	}

	public float SuspensionSpringStiffnessPercent
	{
		 get { } //Length: 79
	}

	public float SuspensionUpperLimit
	{
		 get { } //Length: 79
	}

	public float WheelRadius
	{
		 get { } //Length: 79
	}

	public VehicleSuspensionSettingsOverrideModel(VehicleSuspensionSettingsOverrideData data) { }

	public bool get_OverrideEnabled() { }

	public float get_SuspensionLowerLimit() { }

	public float get_SuspensionRestLength() { }

	public float get_SuspensionSpringDamperCompressionPercent() { }

	public float get_SuspensionSpringDamperReboundPercent() { }

	public float get_SuspensionSpringStiffnessPercent() { }

	public float get_SuspensionUpperLimit() { }

	public float get_WheelRadius() { }

	public void SetOverrideData(float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius) { }

}

