namespace Models.Data.Settlement.CargoChargeWorkbench;

public class CargoChargeWorkbenchData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoChargeWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryData <CargoInventory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastUpdateTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CargoChargeWorkbenchUpgradesData <Upgrades>k__BackingField; //Field offset: 0x38

	public CargoInventoryData CargoInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CargoChargeWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastUpdateTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchUpgradesData Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchData() { }

	[CompilerGenerated]
	public CargoInventoryData get_CargoInventory() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoChargeWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastUpdateTs() { }

	[CompilerGenerated]
	public CargoChargeWorkbenchUpgradesData get_Upgrades() { }

}

