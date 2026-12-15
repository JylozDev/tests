namespace Models.Messages.Builder;

public class SwapBuilderMessage : Message
{
	private readonly IPrimitiveData<Int32> _firstSlotEntityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _secondSlotEntityId; //Field offset: 0x28

	public int FirstSlotEntityId
	{
		 get { } //Length: 70
	}

	public int SecondSlotEntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SwapBuilderMessage(int firstSlotEntityId, int secondSlotEntityId) { }

	public SwapBuilderMessage() { }

	public int get_FirstSlotEntityId() { }

	public int get_SecondSlotEntityId() { }

	public virtual string get_Type() { }

}

