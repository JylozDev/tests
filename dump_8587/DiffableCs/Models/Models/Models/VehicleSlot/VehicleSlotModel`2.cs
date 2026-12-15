namespace Models.Models.VehicleSlot;

public class VehicleSlotModel
{
	[CompilerGenerated]
	private readonly TVehicleSlotDescription <Description>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IPrimitiveData<TVehicle> <Data>k__BackingField; //Field offset: 0x0

	public IPrimitiveData<TVehicle> Data
	{
		[CompilerGenerated]
		 get { } //Length: 43
	}

	public TVehicleSlotDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 168
	}

	public bool IsEmpty
	{
		 get { } //Length: 169
	}

	public TVehicle Vehicle
	{
		 get { } //Length: 210
		 set { } //Length: 269
	}

	public VehicleSlotModel`2(TVehicleSlotDescription description, IPrimitiveData<TVehicle> data) { }

	[CompilerGenerated]
	public IPrimitiveData<TVehicle> get_Data() { }

	[CompilerGenerated]
	public TVehicleSlotDescription get_Description() { }

	public bool get_IsEmpty() { }

	public TVehicle get_Vehicle() { }

	public void set_Vehicle(TVehicle value) { }

}

