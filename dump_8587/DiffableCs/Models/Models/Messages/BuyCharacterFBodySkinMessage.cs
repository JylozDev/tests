namespace Models.Messages;

public class BuyCharacterFBodySkinMessage : Message
{
	private readonly IPrimitiveData<CharacterFBodyDescription> _skin; //Field offset: 0x20

	public CharacterFBodyDescription Skin
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCharacterFBodySkinMessage(CharacterFBodyDescription skin) { }

	public BuyCharacterFBodySkinMessage() { }

	public CharacterFBodyDescription get_Skin() { }

	public virtual string get_Type() { }

}

