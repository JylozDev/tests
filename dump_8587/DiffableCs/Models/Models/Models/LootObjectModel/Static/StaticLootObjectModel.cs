namespace Models.Models.LootObjectModel.Static;

public class StaticLootObjectModel : LootObjectModel
{
	[CompilerGenerated]
	private readonly StaticLootObjectDescription <Description>k__BackingField; //Field offset: 0x18

	public StaticLootObjectDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual LootObjectItemDescription Item
	{
		 get { } //Length: 29
	}

	public StaticLootObjectModel(IPrimitiveData<Boolean> isTaken, StaticLootObjectDescription description) { }

	[CompilerGenerated]
	public StaticLootObjectDescription get_Description() { }

	public virtual LootObjectItemDescription get_Item() { }

}

