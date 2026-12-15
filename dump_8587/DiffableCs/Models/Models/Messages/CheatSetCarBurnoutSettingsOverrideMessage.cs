namespace Models.Messages;

public class CheatSetCarBurnoutSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _burnoutStartMaxLinearVelocity; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _burnoutStartMaxAngularVelocity; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _burnoutMaxLinearVelocity; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _burnoutMaxAngularVelocity; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _torqueAcceleration; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _rotationAxisPairFrictionStiffness; //Field offset: 0x50
	private readonly IPrimitiveData<Single> _outerFrictionStiffness; //Field offset: 0x58

	public float BurnoutMaxAngularVelocity
	{
		 get { } //Length: 70
	}

	public float BurnoutMaxLinearVelocity
	{
		 get { } //Length: 70
	}

	public float BurnoutStartMaxAngularVelocity
	{
		 get { } //Length: 70
	}

	public float BurnoutStartMaxLinearVelocity
	{
		 get { } //Length: 70
	}

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public float OuterFrictionStiffness
	{
		 get { } //Length: 70
	}

	public float RotationAxisPairFrictionStiffness
	{
		 get { } //Length: 70
	}

	public float TorqueAcceleration
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarBurnoutSettingsOverrideMessage(CarDescription car, float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness) { }

	public CheatSetCarBurnoutSettingsOverrideMessage() { }

	public float get_BurnoutMaxAngularVelocity() { }

	public float get_BurnoutMaxLinearVelocity() { }

	public float get_BurnoutStartMaxAngularVelocity() { }

	public float get_BurnoutStartMaxLinearVelocity() { }

	public CarDescription get_Car() { }

	public float get_OuterFrictionStiffness() { }

	public float get_RotationAxisPairFrictionStiffness() { }

	public float get_TorqueAcceleration() { }

	public virtual string get_Type() { }

}

