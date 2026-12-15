namespace ClientCore.DataModels;

public interface IDataModels
{

	public IBattleEntityDataModels BattleEntityDataModels
	{
		 get { } //Length: 0
	}

	public IDataModel ClanBattleDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel ClanBattleTeamPositionsDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel PlayerBattleDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel PlayerCharacterDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel PlayerPartyDataModel
	{
		 get { } //Length: 0
	}

	public Dictionary<PlayerRoleDescription, IDataModel> RoleDataModels
	{
		 get { } //Length: 0
	}

	public IDataModel SettlementDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel ShooterDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel WorldDataModel
	{
		 get { } //Length: 0
	}

	public IDataModel WorldSettingsOverrideDataModel
	{
		 get { } //Length: 0
	}

	public IBattleEntityDataModels get_BattleEntityDataModels() { }

	public IDataModel get_ClanBattleDataModel() { }

	public IDataModel get_ClanBattleTeamPositionsDataModel() { }

	public IDataModel get_PlayerBattleDataModel() { }

	public IDataModel get_PlayerCharacterDataModel() { }

	public IDataModel get_PlayerPartyDataModel() { }

	public Dictionary<PlayerRoleDescription, IDataModel> get_RoleDataModels() { }

	public IDataModel get_SettlementDataModel() { }

	public IDataModel get_ShooterDataModel() { }

	public IDataModel get_WorldDataModel() { }

	public IDataModel get_WorldSettingsOverrideDataModel() { }

}

