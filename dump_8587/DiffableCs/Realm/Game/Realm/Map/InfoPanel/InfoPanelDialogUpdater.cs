namespace Game.Realm.Map.InfoPanel;

public class InfoPanelDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IDisposableContent<RealmInfoPanelDialogView> content; //Field offset: 0x20
		public IInputHandler handler; //Field offset: 0x28

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly InfoPanelDialogModel _dialogModel; //Field offset: 0x18
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x20
	private readonly RealmModel _realmModel; //Field offset: 0x28
	private readonly FeatureTogglesScriptableObject _featureToggles; //Field offset: 0x30

	public InfoPanelDialogUpdater(RealmModel realmModel, GlobalModel globalModel, RealmScreenContent realmScreenContent, GlobalScreenContent globalScreenContent, RealmGridView realmGridView, Transform dialogContainer, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, UpdaterPool updaterPool) { }

	public override void Update() { }

}

