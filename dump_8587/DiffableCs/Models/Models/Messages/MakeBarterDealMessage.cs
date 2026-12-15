namespace Models.Messages;

public class MakeBarterDealMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _recipeIndex; //Field offset: 0x28

	public int RecipeIndex
	{
		 get { } //Length: 70
	}

	public int TraderEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public MakeBarterDealMessage(int entityId, int recipeIndex) { }

	public MakeBarterDealMessage() { }

	public int get_RecipeIndex() { }

	public int get_TraderEntityId() { }

	public virtual string get_Type() { }

}

