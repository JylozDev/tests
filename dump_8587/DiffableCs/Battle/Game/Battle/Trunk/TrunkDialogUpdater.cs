namespace Game.Battle.Trunk;

public class TrunkDialogUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public TrunkModel trunkModel; //Field offset: 0x10
		public TrunkDialogView trunkUIView; //Field offset: 0x18
		public SelectedCargoModel selectedCargoModel; //Field offset: 0x20
		public IDisposable trunkDisposableContent; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal bool <Init>b__0() { }

		internal void <Init>b__1() { }

		internal bool <Init>b__2() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20

	public TrunkDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TrunkDialogUpdater Init(Trunk currentInventoryModel, GlobalModel globalModel, List<IUpdater> mainInputUpdaters, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, BattleActions actions, GlobalUISoundModel uiSoundModel, PersonalNotificationModel notificationModel, PlayerEntityModel player, Camera uiCamera, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

	private void SetHeader(int id, string ownerClanTag, string ownerNickname, TrunkDialogView trunkDialogView, IBattleEntitiesModel battleEntitiesModel, CarSkinViewDescriptions carSkinViewDescriptions) { }

}

