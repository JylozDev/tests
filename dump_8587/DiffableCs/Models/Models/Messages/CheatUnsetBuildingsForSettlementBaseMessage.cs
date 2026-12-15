namespace Models.Messages;

public class CheatUnsetBuildingsForSettlementBaseMessage : Message
{
	private readonly IPrimitiveData<Int32> _spotIndex; //Field offset: 0x20

	public int SpotIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatUnsetBuildingsForSettlementBaseMessage(int spotIndex) { }

	public CheatUnsetBuildingsForSettlementBaseMessage() { }

	public int get_SpotIndex() { }

	public virtual string get_Type() { }

}

