namespace Game.Global.Chat;

public class GlobalChatsUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x18
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenLoadedContent; //Field offset: 0x20
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x28
	private IRegisterDisposable _disposable; //Field offset: 0x30
	private IUpdater _updater; //Field offset: 0x38
	private bool _isGlobalContentLoaded; //Field offset: 0x40

	public GlobalChatsUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenLoadedContent, ReceivedRequestsModel receivedRequestsModel) { }

	public override void Update() { }

}

