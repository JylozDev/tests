namespace Models.Models.RegionUserClan;

public class CreateClanParamsModel
{
	private readonly RegionUserCreateClanData _data; //Field offset: 0x10

	public string Description
	{
		 get { } //Length: 79
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 195
	}

	public ClanEnterTypeDescription EnterType
	{
		 get { } //Length: 195
	}

	public ClanLanguageDescription Language
	{
		 get { } //Length: 195
	}

	public CreateClanParamsModel(RegionUserCreateClanData data) { }

	public string get_Description() { }

	public ClanEmblemDescription get_Emblem() { }

	public ClanEnterTypeDescription get_EnterType() { }

	public ClanLanguageDescription get_Language() { }

	public void Set(ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description) { }

	public void Unset() { }

}

