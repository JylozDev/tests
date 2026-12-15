namespace ClientCore.DataModels;

public class DataModels : IDataModels
{
	private readonly IReadBinarySerializer _fromSerializer; //Field offset: 0x10
	private readonly IReadBinarySerializer _updateSerializer; //Field offset: 0x18
	private readonly IWriteBinarySerializer _writeSerializer; //Field offset: 0x20
	private readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IBattleEntityDataModels <BattleEntityDataModels>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IDataModel <WorldDataModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IDataModel <PlayerBattleDataModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IDataModel <PlayerCharacterDataModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IDataModel <PlayerPartyDataModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Dictionary<PlayerRoleDescription, IDataModel> <RoleDataModels>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IDataModel <WorldSettingsOverrideDataModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IDataModel <ShooterDataModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IDataModel <SettlementDataModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IDataModel <ClanBattleDataModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IDataModel <ClanBattleTeamPositionsDataModel>k__BackingField; //Field offset: 0x80

	public override IBattleEntityDataModels BattleEntityDataModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel ClanBattleDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel ClanBattleTeamPositionsDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override IDataModel PlayerBattleDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel PlayerCharacterDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel PlayerPartyDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Dictionary<PlayerRoleDescription, IDataModel> RoleDataModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel SettlementDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel ShooterDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel WorldDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataModel WorldSettingsOverrideDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DataModels(IBattleData battleData, IData playerBattleData, IData playerCharacterData, IData playerPartyData, IData clanBattleTeamPositionsData) { }

	private IDataModel BuildDataModel(bool isPredictable, IData data) { }

	[CompilerGenerated]
	public override IBattleEntityDataModels get_BattleEntityDataModels() { }

	[CompilerGenerated]
	public override IDataModel get_ClanBattleDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_ClanBattleTeamPositionsDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_PlayerBattleDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_PlayerCharacterDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_PlayerPartyDataModel() { }

	[CompilerGenerated]
	public override Dictionary<PlayerRoleDescription, IDataModel> get_RoleDataModels() { }

	[CompilerGenerated]
	public override IDataModel get_SettlementDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_ShooterDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_WorldDataModel() { }

	[CompilerGenerated]
	public override IDataModel get_WorldSettingsOverrideDataModel() { }

}

