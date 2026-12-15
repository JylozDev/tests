namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18
		public InputHandlersManager inputHandlersManager; //Field offset: 0x20
		public IInputHandler inputHandler; //Field offset: 0x28
		public IDisposableContent<TaxCollectionDialogView> content; //Field offset: 0x30

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly TaxCollectionDialogModel _dialogModel; //Field offset: 0x18
	private readonly TaxCollectionDialogView _dialogView; //Field offset: 0x20
	private IUpdater _activeTabUpdater; //Field offset: 0x28

	public TaxCollectionDialogUpdater(GlobalModel globalModel, BattleModel battleModel, Transform dialogContainer, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, InputActions inputActions, InputHandlersManager inputHandlersManager, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

