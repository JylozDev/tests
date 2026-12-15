namespace Game.Global;

public class SwitchRealmDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public SwitchRealmDialogModel switchRealmDialogModel; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18
		public InputHandlersManager inputHandlersManager; //Field offset: 0x20
		public IInputHandler inputHandler; //Field offset: 0x28
		public IDisposable disposableContent; //Field offset: 0x30
		public IDisposableContent<RealmIdInputValidator> validatorContent; //Field offset: 0x38

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	private const int _realmIdMaxLength = 10; //Field offset: 0x0
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly RegionsInfoModel _regionsInfo; //Field offset: 0x18
	private readonly SwitchRealmLocalization _switchRealmLocalization; //Field offset: 0x20

	public SwitchRealmDialogUpdater(SwitchRealmDialogModel switchRealmDialogModel, CommunitySelectionDialogModel communitySelectionDialogModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, RealmTypeViewDescriptions realmTypeViewDescriptions, Transform uiParent, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, NetworkStatusModel networkStatusModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private static void SelectFirstCommunityOnTouch(SwitchRealmDialogModel switchRealmDialogModel) { }

	public override void Update() { }

	private bool ValidateLength(string text, out IText error) { }

}

