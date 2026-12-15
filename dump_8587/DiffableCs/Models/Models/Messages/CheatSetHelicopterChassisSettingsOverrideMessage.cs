namespace Models.Messages;

public class CheatSetHelicopterChassisSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _frictionAcceleration; //Field offset: 0x28

	public float FrictionAcceleration
	{
		 get { } //Length: 70
	}

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetHelicopterChassisSettingsOverrideMessage(HelicopterDescription helicopter, float frictionAcceleration) { }

	public CheatSetHelicopterChassisSettingsOverrideMessage() { }

	public float get_FrictionAcceleration() { }

	public HelicopterDescription get_Helicopter() { }

	public virtual string get_Type() { }

}

