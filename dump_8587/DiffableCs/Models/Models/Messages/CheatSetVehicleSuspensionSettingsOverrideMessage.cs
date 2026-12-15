namespace Models.Messages;

public abstract class CheatSetVehicleSuspensionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<Single> _suspensionRestLength; //Field offset: 0x20
	private readonly IPrimitiveData<Single> _suspensionUpperLimit; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _suspensionLowerLimit; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _suspensionSpringStiffnessPercent; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _suspensionSpringDamperCompressionPercent; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _suspensionSpringDamperReboundPercent; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _wheelRadius; //Field offset: 0x50

	public float SuspensionLowerLimit
	{
		 get { } //Length: 70
	}

	public float SuspensionRestLength
	{
		 get { } //Length: 70
	}

	public float SuspensionSpringDamperCompressionPercent
	{
		 get { } //Length: 70
	}

	public float SuspensionSpringDamperReboundPercent
	{
		 get { } //Length: 70
	}

	public float SuspensionSpringStiffnessPercent
	{
		 get { } //Length: 70
	}

	public float SuspensionUpperLimit
	{
		 get { } //Length: 70
	}

	public float WheelRadius
	{
		 get { } //Length: 70
	}

	protected CheatSetVehicleSuspensionSettingsOverrideMessage(float suspensionRestLength, float suspensionUpperLimit, float suspensionLowerLimit, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float wheelRadius) { }

	protected CheatSetVehicleSuspensionSettingsOverrideMessage() { }

	public float get_SuspensionLowerLimit() { }

	public float get_SuspensionRestLength() { }

	public float get_SuspensionSpringDamperCompressionPercent() { }

	public float get_SuspensionSpringDamperReboundPercent() { }

	public float get_SuspensionSpringStiffnessPercent() { }

	public float get_SuspensionUpperLimit() { }

	public float get_WheelRadius() { }

}

