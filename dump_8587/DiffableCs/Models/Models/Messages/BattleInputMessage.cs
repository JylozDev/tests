namespace Models.Messages;

public class BattleInputMessage : Message
{
	private readonly IPrimitiveData<Int64> _worldStateIndex; //Field offset: 0x20
	private readonly BattleInputMessageData _previousInput; //Field offset: 0x28
	private readonly BattleInputMessageData _currentInput; //Field offset: 0x30

	public BattleInputData CurrentInput
	{
		 get { } //Length: 190
	}

	public BattleInputData PreviousInput
	{
		 get { } //Length: 190
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public long WorldStateIndex
	{
		 get { } //Length: 70
	}

	public BattleInputMessage() { }

	public BattleInputData get_CurrentInput() { }

	public BattleInputData get_PreviousInput() { }

	public virtual string get_Type() { }

	public long get_WorldStateIndex() { }

	public void Set(long worldStateIndex, in BattleInputData previousInput, in BattleInputData currentInput) { }

}

