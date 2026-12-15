namespace Models.Models.LootObjectModel;

public abstract class LootObjectModel : ILootObjectModel
{
	private readonly IPrimitiveData<Boolean> _isTaken; //Field offset: 0x10

	public override bool IsTaken
	{
		 get { } //Length: 70
	}

	public abstract LootObjectItemDescription Item
	{
		 get { } //Length: 0
	}

	protected LootObjectModel(IPrimitiveData<Boolean> isTaken) { }

	public override bool get_IsTaken() { }

	public abstract LootObjectItemDescription get_Item() { }

	public override void Reset() { }

	public override void Take() { }

}

