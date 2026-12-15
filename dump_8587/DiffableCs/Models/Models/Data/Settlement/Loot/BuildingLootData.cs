namespace Models.Data.Settlement.Loot;

public class BuildingLootData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RemoveTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasCargo>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Boolean> HasCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> RemoveTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingLootData(DatabaseBuilderLootData data) { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RemoveTs() { }

}

