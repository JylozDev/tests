namespace Game.Battle.Entities.BuyerEntity;

public class BuyerCashLootPointUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public BuyerCashLootPointUpdater <>4__this; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <.ctor>b__0() { }

	}

	private readonly CashLootNodeView _view; //Field offset: 0x10
	private readonly BuyerCashLootNodeEntityModel _cashLootNodeEntityModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly IUpdater _updater; //Field offset: 0x28
	private readonly ITargetSubsystem _targetSubsystem; //Field offset: 0x30
	private readonly BuyerCashLootPointTargetProvider _targetProvider; //Field offset: 0x38
	private readonly BuyerCashLootPointTargetActions _actions; //Field offset: 0x40
	private readonly ITargetObject _targetObject; //Field offset: 0x48
	private int _currentCashAmount; //Field offset: 0x50
	private bool _isTargetBindingAdded; //Field offset: 0x54

	public BuyerCashLootPointUpdater(BuyerCashLootNodeEntityModel cashLootNodeEntityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable) { }

	private void AddTargetBinding() { }

	private void RemoveTargetBinding() { }

	public override void Update() { }

}

