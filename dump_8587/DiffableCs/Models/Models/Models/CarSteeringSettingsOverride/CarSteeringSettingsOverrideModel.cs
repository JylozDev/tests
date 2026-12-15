namespace Models.Models.CarSteeringSettingsOverride;

public class CarSteeringSettingsOverrideModel
{
	private readonly CarSteeringSettingsOverrideData _data; //Field offset: 0x10
	private int _dataVersion; //Field offset: 0x18
	private Curve _maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x20
	private Curve _steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x28

	public float MaxSteeringAngle
	{
		 get { } //Length: 79
	}

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 26
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 85
	}

	public float SteeringAngleChangeSpeed
	{
		 get { } //Length: 79
	}

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 26
	}

	public CarSteeringSettingsOverrideModel(CarSteeringSettingsOverrideData data) { }

	private void AlignLocalVersionWithDataVersion() { }

	public float get_MaxSteeringAngle() { }

	public Curve get_MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve() { }

	public bool get_OverrideEnabled() { }

	public float get_SteeringAngleChangeSpeed() { }

	public Curve get_SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve() { }

	public void SetOverrideData(Byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float maxSteeringAngle, Byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed) { }

}

