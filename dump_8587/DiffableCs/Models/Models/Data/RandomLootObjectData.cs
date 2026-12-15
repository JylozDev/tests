namespace Models.Data;

public class RandomLootObjectData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<LootObjectItemDescription> <Item>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsTaken>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Boolean> IsTaken
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<LootObjectItemDescription> Item
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RandomLootObjectData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsTaken() { }

	[CompilerGenerated]
	public IPrimitiveData<LootObjectItemDescription> get_Item() { }

}

