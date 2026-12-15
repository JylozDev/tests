namespace Framework.Ecs.Message;

public abstract class Message : CompositeData, IMessage, IData
{
	public const int MaxTypeLength = 64; //Field offset: 0x0

	[Nullable(1)]
	public abstract string Type
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	protected Message() { }

	[NullableContext(1)]
	public abstract string get_Type() { }

}

