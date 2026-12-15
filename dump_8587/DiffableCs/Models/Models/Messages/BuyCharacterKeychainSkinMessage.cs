namespace Models.Messages;

public class BuyCharacterKeychainSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterKeychainDescription> _skin; //Field offset: 0x20

	public CharacterKeychainDescription Skin
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public BuyCharacterKeychainSkinMessage(CharacterKeychainDescription skin) { }

	public BuyCharacterKeychainSkinMessage() { }

	public CharacterKeychainDescription get_Skin() { }

	public virtual string get_Type() { }

}

