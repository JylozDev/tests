namespace Models.Messages.Clan;

public class CreateClanMessage : Message
{
	private readonly IPrimitiveData<String> _name; //Field offset: 0x20
	private readonly IPrimitiveData<String> _tag; //Field offset: 0x28
	private readonly IPrimitiveData<ClanEnterTypeDescription> _enterType; //Field offset: 0x30
	private readonly IPrimitiveData<ClanLanguageDescription> _language; //Field offset: 0x38
	private readonly IPrimitiveData<ClanEmblemDescription> _emblem; //Field offset: 0x40
	private readonly IPrimitiveData<String> _description; //Field offset: 0x48

	public string Description
	{
		 get { } //Length: 70
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 70
	}

	public ClanEnterTypeDescription EnterType
	{
		 get { } //Length: 70
	}

	public ClanLanguageDescription Language
	{
		 get { } //Length: 70
	}

	public string Name
	{
		 get { } //Length: 70
	}

	public string Tag
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CreateClanMessage(string name, string tag, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description) { }

	public CreateClanMessage() { }

	public string get_Description() { }

	public ClanEmblemDescription get_Emblem() { }

	public ClanEnterTypeDescription get_EnterType() { }

	public ClanLanguageDescription get_Language() { }

	public string get_Name() { }

	public string get_Tag() { }

	public virtual string get_Type() { }

}

