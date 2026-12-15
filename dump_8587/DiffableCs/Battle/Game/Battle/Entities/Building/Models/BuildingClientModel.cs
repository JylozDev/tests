namespace Game.Battle.Entities.Building.Models;

public class BuildingClientModel
{
	private readonly List<BattleNpcModel> _battleNPCs; //Field offset: 0x10
	private readonly List<LootNodeEntityModel> _lootNodes; //Field offset: 0x18
	private readonly List<RandomLootEntityModel> _randomLoots; //Field offset: 0x20
	private readonly List<StaticLootEntityModel> _staticLoots; //Field offset: 0x28

	public IEnumerable<BattleNpcModel> BattleNPCs
	{
		 get { } //Length: 5
	}

	public IEnumerable<LootNodeEntityModel> LootNodes
	{
		 get { } //Length: 5
	}

	public IEnumerable<RandomLootEntityModel> RandomLoots
	{
		 get { } //Length: 5
	}

	public IEnumerable<StaticLootEntityModel> StaticLoots
	{
		 get { } //Length: 5
	}

	public BuildingClientModel(IBuildingModel serverModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel) { }

	public IEnumerable<BattleNpcModel> get_BattleNPCs() { }

	public IEnumerable<LootNodeEntityModel> get_LootNodes() { }

	public IEnumerable<RandomLootEntityModel> get_RandomLoots() { }

	public IEnumerable<StaticLootEntityModel> get_StaticLoots() { }

}

