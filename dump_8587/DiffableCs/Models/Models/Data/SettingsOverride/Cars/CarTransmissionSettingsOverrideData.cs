namespace Models.Data.SettingsOverride.Cars;

public class CarTransmissionSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DataVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte[]> <ForwardGears>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <DriveForceAcceleration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <ReverseDriveForceAcceleration>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <BrakeForceAcceleration>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GearShiftDuration>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GearShiftCooldown>k__BackingField; //Field offset: 0x50

	public IPrimitiveData<Single> BrakeForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DataVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> DriveForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Byte[]> ForwardGears
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> GearShiftCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> GearShiftDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> ReverseDriveForceAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTransmissionSettingsOverrideData() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_BrakeForceAcceleration() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DataVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_DriveForceAcceleration() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte[]> get_ForwardGears() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GearShiftCooldown() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GearShiftDuration() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_ReverseDriveForceAcceleration() { }

}

