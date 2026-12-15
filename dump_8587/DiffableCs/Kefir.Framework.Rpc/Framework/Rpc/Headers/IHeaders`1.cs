namespace Framework.Rpc.Headers;

[NullableContext(2)]
public interface IHeaders
{

	public byte Count
	{
		 get { } //Length: 0
	}

	public byte get_Count() { }

}

