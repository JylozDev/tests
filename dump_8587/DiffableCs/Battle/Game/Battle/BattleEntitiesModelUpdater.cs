namespace Game.Battle;

public class BattleEntitiesModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BattleCharacterData> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal BattleCharacterData <.ctor>b__18_0() { }

	}

	private readonly int _playerEntityId; //Field offset: 0x10
	private readonly BattleCharacterData _playerBattleCharacterData; //Field offset: 0x18
	private readonly BattleUserTypeDescription _playerUserType; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly IDataModels _dataModels; //Field offset: 0x30
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x38
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x40
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x48
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x50
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x58
	private readonly IDictionary<Int32, IData> _simulatedModels; //Field offset: 0x60
	private readonly EntityDataPool<BattleCharacterData> _battleCharacterDataPool; //Field offset: 0x68
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x70
	private readonly IDataUpdatesModel _dataUpdatesModel; //Field offset: 0x78
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x80
	private readonly GlobalModel _globalModel; //Field offset: 0x88
	private bool _isSelfSettlementAndSector; //Field offset: 0x90
	private PlotSlotDescription _plotSlot; //Field offset: 0x98

	public BattleEntitiesModelUpdater(int playerEntityId, BattleCharacterData playerBattleCharacterData, BattleModeDescription battleMode, IDataModels dataModels, IDataTickModel dataTickModel, IUpdatedEntitiesModel updatedEntitiesModel, IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, IDictionary<Int32, IData> simulatedModels, LastSimulatedTickModel lastSimulatedTickModel, IDataUpdatesModel dataUpdatesModel, GlobalModel globalModel) { }

	private void CreateLocationReplicationGroup(LocationReplicationGroupData data) { }

	private void CreateModel(int id, IDataModel dataModel) { }

	private void CreatePlayerCharacterModel() { }

	private void InitializeLastSimulatedTick() { }

	public override void Update() { }

	private void UpdateSimulatedData(int id, IData data) { }

}

