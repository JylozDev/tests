namespace Models.Messages;

public class CheatSetCarUpgradesSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Byte[]> _ecu; //Field offset: 0x28
	private readonly IPrimitiveData<Byte[]> _engineCooling; //Field offset: 0x30
	private readonly IPrimitiveData<Byte[]> _steeringRack; //Field offset: 0x38
	private readonly IPrimitiveData<Byte[]> _suspension; //Field offset: 0x40
	private readonly IPrimitiveData<Byte[]> _turbocharger; //Field offset: 0x48

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public Byte[] Ecu
	{
		 get { } //Length: 70
	}

	public Byte[] EngineCooling
	{
		 get { } //Length: 70
	}

	public Byte[] SteeringRack
	{
		 get { } //Length: 70
	}

	public Byte[] Suspension
	{
		 get { } //Length: 70
	}

	public Byte[] Turbocharger
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarUpgradesSettingsOverrideMessage(CarDescription car, Byte[] ecu, Byte[] engineCooling, Byte[] steeringRack, Byte[] suspension, Byte[] turbocharger) { }

	public CheatSetCarUpgradesSettingsOverrideMessage() { }

	public CarDescription get_Car() { }

	public Byte[] get_Ecu() { }

	public Byte[] get_EngineCooling() { }

	public Byte[] get_SteeringRack() { }

	public Byte[] get_Suspension() { }

	public Byte[] get_Turbocharger() { }

	public virtual string get_Type() { }

}

