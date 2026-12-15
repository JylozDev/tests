namespace Models.Messages;

public class CheatSetCarSteeringSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Byte[]> _maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _maxSteeringAngle; //Field offset: 0x30
	private readonly IPrimitiveData<Byte[]> _steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _steeringAngleChangeSpeed; //Field offset: 0x40

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public float MaxSteeringAngle
	{
		 get { } //Length: 70
	}

	public Byte[] MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 70
	}

	public float SteeringAngleChangeSpeed
	{
		 get { } //Length: 70
	}

	public Byte[] SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarSteeringSettingsOverrideMessage(CarDescription car, Byte[] maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float maxSteeringAngle, Byte[] steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed) { }

	public CheatSetCarSteeringSettingsOverrideMessage() { }

	public CarDescription get_Car() { }

	public float get_MaxSteeringAngle() { }

	public Byte[] get_MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve() { }

	public float get_SteeringAngleChangeSpeed() { }

	public Byte[] get_SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve() { }

	public virtual string get_Type() { }

}

