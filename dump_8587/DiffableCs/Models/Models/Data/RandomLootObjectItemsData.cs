namespace Models.Data;

public class RandomLootObjectItemsData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsFilled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BuildingsRandomLootObjectItemsData <Buildings>k__BackingField; //Field offset: 0x28

	public BuildingsRandomLootObjectItemsData Buildings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsFilled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RandomLootObjectItemsData(ReadOnlyEnum<LocationBuildingDescription> buildings) { }

	[CompilerGenerated]
	public BuildingsRandomLootObjectItemsData get_Buildings() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsFilled() { }

}

