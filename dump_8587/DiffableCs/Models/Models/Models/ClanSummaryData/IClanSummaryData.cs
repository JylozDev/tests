namespace Models.Models.ClanSummaryData;

public interface IClanSummaryData
{

	public string Description
	{
		 get { } //Length: 0
	}

	public ClanEmblemDescription Emblem
	{
		 get { } //Length: 0
	}

	public ClanEnterTypeDescription EnterType
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public ClanLanguageDescription Language
	{
		 get { } //Length: 0
	}

	public string LeaderName
	{
		 get { } //Length: 0
	}

	public int MembersCount
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int OwnedConquestObjectCount
	{
		 get { } //Length: 0
	}

	public int OwnedConquestSectorsCount
	{
		 get { } //Length: 0
	}

	public string Tag
	{
		 get { } //Length: 0
	}

	public string get_Description() { }

	public ClanEmblemDescription get_Emblem() { }

	public ClanEnterTypeDescription get_EnterType() { }

	public string get_Id() { }

	public ClanLanguageDescription get_Language() { }

	public string get_LeaderName() { }

	public int get_MembersCount() { }

	public string get_Name() { }

	public int get_OwnedConquestObjectCount() { }

	public int get_OwnedConquestSectorsCount() { }

	public string get_Tag() { }

}

