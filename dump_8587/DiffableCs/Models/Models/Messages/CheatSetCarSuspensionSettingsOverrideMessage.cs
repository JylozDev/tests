namespace Models.Messages;

public class CheatSetCarSuspensionSettingsOverrideMessage : CheatSetVehicleSuspensionSettingsOverrideMessage
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x58

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarSuspensionSettingsOverrideMessage(CarDescription car, float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius) { }

	public CheatSetCarSuspensionSettingsOverrideMessage() { }

	private void AddProperties() { }

	public CarDescription get_Car() { }

	public virtual string get_Type() { }

}

