namespace Models.Messages;

public class CheatSelfDamageMessage : Message
{
	private readonly IPrimitiveData<Int32> _damage; //Field offset: 0x20

	public int Damage
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSelfDamageMessage(int damage) { }

	public CheatSelfDamageMessage() { }

	public int get_Damage() { }

	public virtual string get_Type() { }

}

