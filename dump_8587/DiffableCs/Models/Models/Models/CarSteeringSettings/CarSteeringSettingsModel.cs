namespace Models.Models.CarSteeringSettings;

public class CarSteeringSettingsModel
{
	private readonly CarSteeringDescription _steeringDescription; //Field offset: 0x10
	private readonly CarSteeringSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float MaxSteeringAngle
	{
		 get { } //Length: 203
	}

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 149
	}

	public float SteeringAngleChangeSpeed
	{
		 get { } //Length: 203
	}

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 149
	}

	public CarSteeringSettingsModel(CarSteeringDescription steeringDescription, CarSteeringSettingsOverrideModel overrideModel) { }

	public float get_MaxSteeringAngle() { }

	public Curve get_MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve() { }

	public float get_SteeringAngleChangeSpeed() { }

	public Curve get_SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve() { }

}

