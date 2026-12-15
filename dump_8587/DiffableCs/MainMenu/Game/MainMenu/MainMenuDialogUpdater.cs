namespace Game.MainMenu;

public class MainMenuDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public InputHandlersManager inputManager; //Field offset: 0x10
		public MainMenuDialogInputUpdater inputUpdater; //Field offset: 0x18
		public IDisposableContent<MainMenuDialogView> dialogContent; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _viewUpdaters; //Field offset: 0x10
	private readonly IUpdater _sceneUpdater; //Field offset: 0x18

	public MainMenuDialogUpdater(MainMenuModalDialogFactory dialogFactory, MainMenuModel mainMenuModel, GlobalModel globalModel, MainMenuScreenContent mainMenuScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRegisterDisposable disposable, InputHandlersManager inputManager, NetworkStatusModel networkStatusModel, IInitedModel regionUserInitedModel, InputActions inputActions) { }

	public override void Update() { }

}

