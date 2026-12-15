namespace Models.Messages;

public class CheatAddCumulativePointsMessage : Message
{
	private readonly IPrimitiveData<Int32> _cumulativePoints; //Field offset: 0x20

	public int CumulativePoints
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatAddCumulativePointsMessage(int cumPoints) { }

	public CheatAddCumulativePointsMessage() { }

	public int get_CumulativePoints() { }

	public virtual string get_Type() { }

}

