namespace Models.Data;

public class PartyVehicleExitData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <UsePartyVehicleEnter>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <VehicleCharacterPublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleSeatSlotDescription> <VehicleSeatSlot>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Boolean> UsePartyVehicleEnter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> VehicleCharacterPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyVehicleExitData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_UsePartyVehicleEnter() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_VehicleCharacterPublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleSeatSlotDescription> get_VehicleSeatSlot() { }

}

