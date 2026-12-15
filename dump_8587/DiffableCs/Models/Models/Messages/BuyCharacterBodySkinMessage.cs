namespace Models.Messages;

public class BuyCharacterBodySkinMessage : Message
{
	private readonly IPrimitiveData<CharacterBodyDescription> _skin; //Field offset: 0x20

	public CharacterBodyDescription Skin
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCharacterBodySkinMessage(CharacterBodyDescription skin) { }

	public BuyCharacterBodySkinMessage() { }

	public CharacterBodyDescription get_Skin() { }

	public virtual string get_Type() { }

}

