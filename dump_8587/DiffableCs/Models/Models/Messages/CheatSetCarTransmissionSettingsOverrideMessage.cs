namespace Models.Messages;

public class CheatSetCarTransmissionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x20
	private readonly IPrimitiveData<Byte[]> _forwardGears; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _driveForceAcceleration; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _reverseDriveForceAcceleration; //Field offset: 0x38
	private readonly IPrimitiveData<Single> _brakeForceAcceleration; //Field offset: 0x40
	private readonly IPrimitiveData<Int64> _gearShiftDuration; //Field offset: 0x48
	private readonly IPrimitiveData<Int64> _gearShiftCooldown; //Field offset: 0x50

	public float BrakeForceAcceleration
	{
		 get { } //Length: 70
	}

	public CarDescription Car
	{
		 get { } //Length: 70
	}

	public float DriveForceAcceleration
	{
		 get { } //Length: 70
	}

	public Byte[] ForwardGears
	{
		 get { } //Length: 70
	}

	public long GearShiftCooldown
	{
		 get { } //Length: 70
	}

	public long GearShiftDuration
	{
		 get { } //Length: 70
	}

	public float ReverseDriveForceAcceleration
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetCarTransmissionSettingsOverrideMessage(CarDescription car, Byte[] forwardGears, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown) { }

	public CheatSetCarTransmissionSettingsOverrideMessage() { }

	public float get_BrakeForceAcceleration() { }

	public CarDescription get_Car() { }

	public float get_DriveForceAcceleration() { }

	public Byte[] get_ForwardGears() { }

	public long get_GearShiftCooldown() { }

	public long get_GearShiftDuration() { }

	public float get_ReverseDriveForceAcceleration() { }

	public virtual string get_Type() { }

}

