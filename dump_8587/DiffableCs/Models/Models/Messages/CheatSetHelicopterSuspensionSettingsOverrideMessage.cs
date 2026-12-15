namespace Models.Messages;

public class CheatSetHelicopterSuspensionSettingsOverrideMessage : CheatSetVehicleSuspensionSettingsOverrideMessage
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x58

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetHelicopterSuspensionSettingsOverrideMessage(HelicopterDescription helicopter, float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius) { }

	public CheatSetHelicopterSuspensionSettingsOverrideMessage() { }

	private void AddProperties() { }

	public HelicopterDescription get_Helicopter() { }

	public virtual string get_Type() { }

}

