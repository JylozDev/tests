namespace Models.Messages.EOS;

public class SetEOSProductUserIdMessage : Message
{
	private readonly IPrimitiveData<String> _productUserId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _jwt; //Field offset: 0x28

	public string JWT
	{
		 get { } //Length: 70
	}

	public string ProductUserId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SetEOSProductUserIdMessage(string productUserId, string jwt) { }

	public SetEOSProductUserIdMessage() { }

	public string get_JWT() { }

	public string get_ProductUserId() { }

	public virtual string get_Type() { }

}

