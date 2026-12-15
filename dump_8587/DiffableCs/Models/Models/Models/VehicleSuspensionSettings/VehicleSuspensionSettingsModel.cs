namespace Models.Models.VehicleSuspensionSettings;

public class VehicleSuspensionSettingsModel
{
	private readonly VehicleSuspensionDescription _suspensionDescription; //Field offset: 0x10
	private readonly VehicleSuspensionSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float MaxDistanceAlongSuspensionSpringBetweenLinkAndGround
	{
		 get { } //Length: 49
	}

	public float MinDistanceAlongSuspensionSpringBetweenLinkAndGround
	{
		 get { } //Length: 49
	}

	public float SuspensionLowerLimit
	{
		 get { } //Length: 203
	}

	public float SuspensionRestLength
	{
		 get { } //Length: 203
	}

	public float SuspensionSpringDamperCompressionPercent
	{
		 get { } //Length: 203
	}

	public float SuspensionSpringDamperReboundPercent
	{
		 get { } //Length: 203
	}

	public float SuspensionSpringLengthOnMaxCompression
	{
		 get { } //Length: 222
	}

	public float SuspensionSpringLengthOnMaxExtension
	{
		 get { } //Length: 219
	}

	public float SuspensionSpringStiffnessPercent
	{
		 get { } //Length: 203
	}

	public float SuspensionUpperLimit
	{
		 get { } //Length: 203
	}

	public float WheelRadius
	{
		 get { } //Length: 203
	}

	public VehicleSuspensionSettingsModel(VehicleSuspensionDescription suspensionDescription, VehicleSuspensionSettingsOverrideModel overrideModel) { }

	public float get_MaxDistanceAlongSuspensionSpringBetweenLinkAndGround() { }

	public float get_MinDistanceAlongSuspensionSpringBetweenLinkAndGround() { }

	public float get_SuspensionLowerLimit() { }

	public float get_SuspensionRestLength() { }

	public float get_SuspensionSpringDamperCompressionPercent() { }

	public float get_SuspensionSpringDamperReboundPercent() { }

	public float get_SuspensionSpringLengthOnMaxCompression() { }

	public float get_SuspensionSpringLengthOnMaxExtension() { }

	public float get_SuspensionSpringStiffnessPercent() { }

	public float get_SuspensionUpperLimit() { }

	public float get_WheelRadius() { }

}

