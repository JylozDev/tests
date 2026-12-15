namespace Models.Models.BattleDataCollections;

public interface IBattleDataCollections
{

	public IDataCollection Entities
	{
		 get { } //Length: 0
	}

	public IDataCollection PlayerCharacters
	{
		 get { } //Length: 0
	}

	public IDataCollection Players
	{
		 get { } //Length: 0
	}

	public IDataCollection get_Entities() { }

	public IDataCollection get_PlayerCharacters() { }

	public IDataCollection get_Players() { }

}

