namespace Models.Messages;

public class BotMoveDirectionInputData : CompositeData, IPrimitiveData<BotMoveDirectionInput>, IData
{
	private readonly IPrimitiveData<Vector2> _input; //Field offset: 0x20
	private readonly IPrimitiveData<Int64> _time; //Field offset: 0x28

	public override BotMoveDirectionInput Value
	{
		 get { } //Length: 293
		 set { } //Length: 293
	}

	public BotMoveDirectionInputData() { }

	public override BotMoveDirectionInput get_Value() { }

	public override void set_Value(BotMoveDirectionInput value) { }

}

