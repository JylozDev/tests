namespace Models.Models.LootObjectModel.Random;

public class RandomLootObjectModel : LootObjectModel
{
	private readonly IPrimitiveData<LootObjectItemDescription> _item; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RandomLootObjectDescription <Description>k__BackingField; //Field offset: 0x20

	public RandomLootObjectDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsEmpty
	{
		 get { } //Length: 77
	}

	public virtual LootObjectItemDescription Item
	{
		 get { } //Length: 70
	}

	public RandomLootObjectModel(RandomLootObjectData data, RandomLootObjectDescription description) { }

	[CompilerGenerated]
	public RandomLootObjectDescription get_Description() { }

	public bool get_IsEmpty() { }

	public virtual LootObjectItemDescription get_Item() { }

	public virtual void Reset() { }

	public void SetItem(LootObjectItemDescription item) { }

}

