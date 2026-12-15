namespace Models.Data.Car;

public class CarTransmissionData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Gear>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <GearShiftInProcess>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <GearShiftOverTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int32> Gear
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> GearShiftInProcess
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> GearShiftOverTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarTransmissionData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Gear() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_GearShiftInProcess() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_GearShiftOverTs() { }

}

