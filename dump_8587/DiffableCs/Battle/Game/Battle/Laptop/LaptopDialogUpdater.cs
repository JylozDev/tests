namespace Game.Battle.Laptop;

public class LaptopDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public LocationScreenViewModel locationScreenViewModel; //Field offset: 0x20
		public BattleModel battleModel; //Field offset: 0x28
		public LaptopDialogModel dialogModel; //Field offset: 0x30
		public LaptopInputHandler inputHandler; //Field offset: 0x38
		public InventoryModels inventoryModels; //Field offset: 0x40
		public IDisposable dialogDisposable; //Field offset: 0x48

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10
	private readonly IUpdater _shopBuyUpdater; //Field offset: 0x18
	private readonly Scene _activeScene; //Field offset: 0x20

	public LaptopDialogUpdater(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform dialogContainer, InteractRaycastModel interactRaycastModel, InputHandlersManager inputHandlersManager, Camera uiCamera, LocationScreenViewModel locationScreenViewModel, IRoomConnections roomConnections, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

