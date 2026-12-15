namespace Models.Messages.BattlePass;

public class CheatSetBattlePassPointsMessage : Message
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x20

	public int Points
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetBattlePassPointsMessage(int amount) { }

	public CheatSetBattlePassPointsMessage() { }

	public int get_Points() { }

	public virtual string get_Type() { }

}

