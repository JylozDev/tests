namespace Models.Messages;

public class BuyCharacterBagSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterBagDescription> _skin; //Field offset: 0x20

	public CharacterBagDescription Skin
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCharacterBagSkinMessage(CharacterBagDescription skin) { }

	public BuyCharacterBagSkinMessage() { }

	public CharacterBagDescription get_Skin() { }

	public virtual string get_Type() { }

}

