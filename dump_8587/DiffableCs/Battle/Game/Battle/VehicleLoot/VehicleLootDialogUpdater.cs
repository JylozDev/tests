namespace Game.Battle.VehicleLoot;

public class VehicleLootDialogUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public TrunkDialogView trunkUIView; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <Init>b__0() { }

		internal bool <Init>b__1() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private SelectedCargoModel _selectedCargoModel; //Field offset: 0x28
	private IDisposable _trunkDisposableContent; //Field offset: 0x30

	public VehicleLootDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public VehicleLootDialogUpdater Init(VehicleLoot currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, DeviceModel deviceModel, BattleModel battleModel, GlobalUISoundModel uiSoundModel, InteractRaycastModel interactRaycastModel, BattleActions actions, PersonalNotificationModel notificationModel, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

