namespace Models.Models.HelicopterHandlingSettingsOverride;

public class HelicopterHandlingSettingsOverrideModel
{
	private readonly HelicopterHandlingSettingsOverrideData _data; //Field offset: 0x10

	public float LinearVelocityDamping
	{
		 get { } //Length: 79
	}

	public float MainRotorCruiseAcceleration
	{
		 get { } //Length: 79
	}

	public float MainRotorThrustMaxAcceleration
	{
		 get { } //Length: 79
	}

	public float MainRotorThrustMaxDeceleration
	{
		 get { } //Length: 79
	}

	public float MaxHeightHard
	{
		 get { } //Length: 79
	}

	public float MaxHeightSoft
	{
		 get { } //Length: 79
	}

	public float MaxNegativeVerticalVelocity
	{
		 get { } //Length: 79
	}

	public float MaxPositiveVerticalVelocity
	{
		 get { } //Length: 79
	}

	public float MaxTiltAngleCos
	{
		 get { } //Length: 82
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public float RotationAccelerationAroundY
	{
		 get { } //Length: 82
	}

	public float RotationResistanceAroundX
	{
		 get { } //Length: 79
	}

	public float RotationResistanceAroundY
	{
		 get { } //Length: 79
	}

	public float RotationResistanceAroundZ
	{
		 get { } //Length: 79
	}

	public float SideSlipForceModifier
	{
		 get { } //Length: 82
	}

	public float SideSlipTorqueModifier
	{
		 get { } //Length: 82
	}

	public float TiltAccelerationAroundX
	{
		 get { } //Length: 82
	}

	public float TiltAccelerationAroundZ
	{
		 get { } //Length: 82
	}

	public float TiltAdditionalForceModifier
	{
		 get { } //Length: 82
	}

	public HelicopterHandlingSettingsOverrideModel(HelicopterHandlingSettingsOverrideData data) { }

	public float get_LinearVelocityDamping() { }

	public float get_MainRotorCruiseAcceleration() { }

	public float get_MainRotorThrustMaxAcceleration() { }

	public float get_MainRotorThrustMaxDeceleration() { }

	public float get_MaxHeightHard() { }

	public float get_MaxHeightSoft() { }

	public float get_MaxNegativeVerticalVelocity() { }

	public float get_MaxPositiveVerticalVelocity() { }

	public float get_MaxTiltAngleCos() { }

	public bool get_OverrideEnabled() { }

	public float get_RotationAccelerationAroundY() { }

	public float get_RotationResistanceAroundX() { }

	public float get_RotationResistanceAroundY() { }

	public float get_RotationResistanceAroundZ() { }

	public float get_SideSlipForceModifier() { }

	public float get_SideSlipTorqueModifier() { }

	public float get_TiltAccelerationAroundX() { }

	public float get_TiltAccelerationAroundZ() { }

	public float get_TiltAdditionalForceModifier() { }

	public void SetOverrideData(float mainRotorCruiseAcceleration, float mainRotorThrustMaxAcceleration, float mainRotorThrustMaxDeceleration, float maxPositiveVerticalVelocity, float maxNegativeVerticalVelocity, float maxHeightSoft, float maxHeightHard, float linearVelocityDamping, float rotationResistanceAroundX, float rotationResistanceAroundY, float rotationResistanceAroundZ, float tiltAccelerationAroundX, float tiltAccelerationAroundZ, float rotationAccelerationAroundY, float maxTiltAngleCos, float tiltAdditionalForceModifier, float sideSlipForceModifier, float sideSlipTorqueModifier) { }

}

