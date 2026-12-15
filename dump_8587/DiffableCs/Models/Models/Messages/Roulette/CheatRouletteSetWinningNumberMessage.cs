namespace Models.Messages.Roulette;

public class CheatRouletteSetWinningNumberMessage : Message
{
	private readonly IPrimitiveData<Int32> _number; //Field offset: 0x20

	public int Number
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatRouletteSetWinningNumberMessage(int number) { }

	public CheatRouletteSetWinningNumberMessage() { }

	public int get_Number() { }

	public virtual string get_Type() { }

}

