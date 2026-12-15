namespace Game.Battle.Entities.Building.Updaters;

public class ClanBattleLootObjectUpdater : IUpdater
{
	private const int _regularGridCellSize = 30; //Field offset: 0x0
	private const int _regularGridRadius = 45; //Field offset: 0x0
	private readonly LocationDescription _location; //Field offset: 0x10
	private readonly RandomLootObjectItemsData _randomLootObjectItems; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x30
	private readonly ScopesLoadingModel _scopesLoadingModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly RegularGrid _regularGrid; //Field offset: 0x48
	private readonly Dictionary<Int32, IDisposableContent`1<LootObjectView>> _views; //Field offset: 0x50
	private readonly HashSet<Int32> _deactivatedIds; //Field offset: 0x58
	private readonly List<Int32> _foundIds; //Field offset: 0x60
	private readonly List<LootObjectViewDescription> _requestedViews; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Description", "ViewDescription"})]
	private readonly List<ValueTuple`2<RandomLootObjectDescription, LootObjectViewDescription>> _pendingViews; //Field offset: 0x70
	private int _id; //Field offset: 0x78
	private int _cellX; //Field offset: 0x7C
	private int _cellY; //Field offset: 0x80
	private bool _isRandomLootObjectsInited; //Field offset: 0x84

	public ClanBattleLootObjectUpdater(LocationDescription location, RandomLootObjectItemsData randomLootObjectItems, PhysicsSceneModel physicsSceneModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__19_0() { }

	private void CreateLoadedRandomColliderViews() { }

	private void CreateRandomColliderView(RandomLootObjectDescription randomLootObjectDescription, LootObjectViewDescription lootObjectViewDescription) { }

	public void InitRandomLootObjects() { }

	private void RequestRandomColliderView(RandomLootObjectDescription randomLootObjectDescription, LootObjectItemDescription lootObjectItemDescription) { }

	public override void Update() { }

}

