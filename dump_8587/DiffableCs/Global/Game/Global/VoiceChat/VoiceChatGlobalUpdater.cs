namespace Game.Global.VoiceChat;

public class VoiceChatGlobalUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenLoadedContent; //Field offset: 0x18
	private IUpdater[] _updaters; //Field offset: 0x20

	public VoiceChatGlobalUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenLoadedContent) { }

	public override void Update() { }

}

