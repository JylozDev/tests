namespace Models.Messages;

public class ChangeShowMaskMessage : Message
{
	private readonly IPrimitiveData<Boolean> _isEnable; //Field offset: 0x20

	public bool IsEnable
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeShowMaskMessage(bool isEnable) { }

	public ChangeShowMaskMessage() { }

	public bool get_IsEnable() { }

	public virtual string get_Type() { }

}

