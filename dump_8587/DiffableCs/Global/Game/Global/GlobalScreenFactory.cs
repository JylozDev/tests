namespace Game.Global;

public class GlobalScreenFactory : ScreenFactory
{
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BuiltInScreenContent _builtInScreenContent; //Field offset: 0x20
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent; //Field offset: 0x28
	private readonly UiContainersView _uiContainersView; //Field offset: 0x30
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x38

	public GlobalScreenFactory(GlobalModel globalModel, BuiltInScreenContent builtInScreenContent, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent, UiContainersView uiContainersView, InputHandlersManager inputHandlersManager) { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateProcessingDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateServerShutdownNotificationDialog() { }

}

