namespace Models.Messages;

public class BuyCharacterMaskSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterMaskDescription> _skin; //Field offset: 0x20

	public CharacterMaskDescription Skin
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCharacterMaskSkinMessage(CharacterMaskDescription skin) { }

	public BuyCharacterMaskSkinMessage() { }

	public CharacterMaskDescription get_Skin() { }

	public virtual string get_Type() { }

}

