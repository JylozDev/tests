namespace Models.Models.HelicopterHandlingSettings;

public class HelicopterHandlingSettingsModel
{
	private readonly HelicopterHandlingDescription _description; //Field offset: 0x10
	private readonly HelicopterHandlingSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float LinearVelocityDamping
	{
		 get { } //Length: 203
	}

	public float MainRotorCruiseAcceleration
	{
		 get { } //Length: 203
	}

	public float MainRotorThrustMaxAcceleration
	{
		 get { } //Length: 203
	}

	public float MainRotorThrustMaxDeceleration
	{
		 get { } //Length: 203
	}

	public float MaxHeightHard
	{
		 get { } //Length: 203
	}

	public float MaxHeightSoft
	{
		 get { } //Length: 203
	}

	public float MaxNegativeVerticalVelocity
	{
		 get { } //Length: 203
	}

	public float MaxPositiveVerticalVelocity
	{
		 get { } //Length: 203
	}

	public float MaxTiltAngleCos
	{
		 get { } //Length: 206
	}

	public float RotationAccelerationAroundY
	{
		 get { } //Length: 206
	}

	public float RotationResistanceAroundX
	{
		 get { } //Length: 203
	}

	public float RotationResistanceAroundY
	{
		 get { } //Length: 203
	}

	public float RotationResistanceAroundZ
	{
		 get { } //Length: 203
	}

	public float SideSlipForceModifier
	{
		 get { } //Length: 206
	}

	public float SideSlipTorqueModifier
	{
		 get { } //Length: 206
	}

	public float TiltAccelerationAroundX
	{
		 get { } //Length: 206
	}

	public float TiltAccelerationAroundZ
	{
		 get { } //Length: 206
	}

	public float TiltAdditionalForceModifier
	{
		 get { } //Length: 206
	}

	public HelicopterHandlingSettingsModel(HelicopterHandlingDescription description, HelicopterHandlingSettingsOverrideModel overrideModel) { }

	public float get_LinearVelocityDamping() { }

	public float get_MainRotorCruiseAcceleration() { }

	public float get_MainRotorThrustMaxAcceleration() { }

	public float get_MainRotorThrustMaxDeceleration() { }

	public float get_MaxHeightHard() { }

	public float get_MaxHeightSoft() { }

	public float get_MaxNegativeVerticalVelocity() { }

	public float get_MaxPositiveVerticalVelocity() { }

	public float get_MaxTiltAngleCos() { }

	public float get_RotationAccelerationAroundY() { }

	public float get_RotationResistanceAroundX() { }

	public float get_RotationResistanceAroundY() { }

	public float get_RotationResistanceAroundZ() { }

	public float get_SideSlipForceModifier() { }

	public float get_SideSlipTorqueModifier() { }

	public float get_TiltAccelerationAroundX() { }

	public float get_TiltAccelerationAroundZ() { }

	public float get_TiltAdditionalForceModifier() { }

}

