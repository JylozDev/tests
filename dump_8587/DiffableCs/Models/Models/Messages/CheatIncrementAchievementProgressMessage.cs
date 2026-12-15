namespace Models.Messages;

public class CheatIncrementAchievementProgressMessage : Message
{
	private readonly IPrimitiveData<AchievementDescription> _achievement; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x28

	public AchievementDescription Achievement
	{
		 get { } //Length: 181
	}

	public int Amount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatIncrementAchievementProgressMessage(AchievementDescription achievement, int amount = 1) { }

	public CheatIncrementAchievementProgressMessage() { }

	public AchievementDescription get_Achievement() { }

	public int get_Amount() { }

	public virtual string get_Type() { }

}

