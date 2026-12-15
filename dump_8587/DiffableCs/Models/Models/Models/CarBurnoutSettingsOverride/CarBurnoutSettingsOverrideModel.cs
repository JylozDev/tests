namespace Models.Models.CarBurnoutSettingsOverride;

public class CarBurnoutSettingsOverrideModel
{
	private readonly CarBurnoutSettingsOverrideData _data; //Field offset: 0x10

	public float BurnoutMaxAngularVelocity
	{
		 get { } //Length: 79
	}

	public float BurnoutMaxAngularVelocitySqr
	{
		 get { } //Length: 157
	}

	public float BurnoutMaxLinearVelocity
	{
		 get { } //Length: 79
	}

	public float BurnoutMaxLinearVelocitySqr
	{
		 get { } //Length: 157
	}

	public float BurnoutStartMaxAngularVelocity
	{
		 get { } //Length: 79
	}

	public float BurnoutStartMaxAngularVelocitySqr
	{
		 get { } //Length: 157
	}

	public float BurnoutStartMaxLinearVelocity
	{
		 get { } //Length: 79
	}

	public float BurnoutStartMaxLinearVelocitySqr
	{
		 get { } //Length: 157
	}

	public float OuterFrictionStiffness
	{
		 get { } //Length: 79
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 79
	}

	public float RotationAxisPairFrictionStiffness
	{
		 get { } //Length: 79
	}

	public float TorqueAcceleration
	{
		 get { } //Length: 79
	}

	public CarBurnoutSettingsOverrideModel(CarBurnoutSettingsOverrideData data) { }

	public float get_BurnoutMaxAngularVelocity() { }

	public float get_BurnoutMaxAngularVelocitySqr() { }

	public float get_BurnoutMaxLinearVelocity() { }

	public float get_BurnoutMaxLinearVelocitySqr() { }

	public float get_BurnoutStartMaxAngularVelocity() { }

	public float get_BurnoutStartMaxAngularVelocitySqr() { }

	public float get_BurnoutStartMaxLinearVelocity() { }

	public float get_BurnoutStartMaxLinearVelocitySqr() { }

	public float get_OuterFrictionStiffness() { }

	public bool get_OverrideEnabled() { }

	public float get_RotationAxisPairFrictionStiffness() { }

	public float get_TorqueAcceleration() { }

	public void SetOverrideData(float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness) { }

}

