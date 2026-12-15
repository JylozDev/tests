namespace Game.Battle.LootDialog;

public class LootDialogUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ContainerInventoryEntityModel <containerInventory>5__2; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Init>b__0(LocationContainerDescription c) { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private InventoryDialogModel _inventoryDialogModel; //Field offset: 0x28
	private IDisposable _disposableContent; //Field offset: 0x30

	public LootDialogUpdater() { }

	private void Close() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootDialogUpdater Init(Loot currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, SoundEmitter soundEmitter, BattleModel battleModel, InteractRaycastModel interactRaycastModel, BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

