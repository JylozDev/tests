namespace Models.Models.CarBurnoutSettings;

public class CarBurnoutSettingsModel
{
	private readonly CarBurnoutDescription _burnoutDescription; //Field offset: 0x10
	private readonly CarBurnoutSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float BurnoutMaxAngularVelocity
	{
		 get { } //Length: 203
	}

	public float BurnoutMaxAngularVelocitySqr
	{
		 get { } //Length: 302
	}

	public float BurnoutMaxLinearVelocity
	{
		 get { } //Length: 203
	}

	public float BurnoutMaxLinearVelocitySqr
	{
		 get { } //Length: 302
	}

	public float BurnoutStartMaxAngularVelocity
	{
		 get { } //Length: 203
	}

	public float BurnoutStartMaxAngularVelocitySqr
	{
		 get { } //Length: 302
	}

	public float BurnoutStartMaxLinearVelocity
	{
		 get { } //Length: 203
	}

	public float BurnoutStartMaxLinearVelocitySqr
	{
		 get { } //Length: 302
	}

	public float OuterFrictionStiffness
	{
		 get { } //Length: 203
	}

	public float RotationAxisPairFrictionStiffness
	{
		 get { } //Length: 203
	}

	public float TorqueAcceleration
	{
		 get { } //Length: 203
	}

	public CarBurnoutSettingsModel(CarBurnoutDescription burnoutDescription, CarBurnoutSettingsOverrideModel overrideModel) { }

	public float get_BurnoutMaxAngularVelocity() { }

	public float get_BurnoutMaxAngularVelocitySqr() { }

	public float get_BurnoutMaxLinearVelocity() { }

	public float get_BurnoutMaxLinearVelocitySqr() { }

	public float get_BurnoutStartMaxAngularVelocity() { }

	public float get_BurnoutStartMaxAngularVelocitySqr() { }

	public float get_BurnoutStartMaxLinearVelocity() { }

	public float get_BurnoutStartMaxLinearVelocitySqr() { }

	public float get_OuterFrictionStiffness() { }

	public float get_RotationAxisPairFrictionStiffness() { }

	public float get_TorqueAcceleration() { }

}

