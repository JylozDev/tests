namespace Framework.Ecs.Message;

[NullableContext(1)]
public interface IMessage : IData
{

	public string Type
	{
		 get { } //Length: 0
	}

	public string get_Type() { }

}

