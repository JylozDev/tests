namespace Models.Messages.EOS;

public class ClientIntegrityViolatedMessage : Message
{
	private readonly IPrimitiveData<Int32> _violationType; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public int ViolationType
	{
		 get { } //Length: 70
	}

	public ClientIntegrityViolatedMessage(int violationType) { }

	public ClientIntegrityViolatedMessage() { }

	public virtual string get_Type() { }

	public int get_ViolationType() { }

}

