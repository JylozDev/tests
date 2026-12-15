namespace Game.Global.Sounds;

public class SoundStatesUpdater : IUpdater
{
	private readonly SpaceSoundModel _spaceSoundModel; //Field offset: 0x10
	private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent; //Field offset: 0x18
	private readonly GameObject _mainEventObject; //Field offset: 0x20
	private bool _isStarted; //Field offset: 0x28
	private Nullable<SpaceSoundStates> _state; //Field offset: 0x2C

	public SoundStatesUpdater(SpaceSoundModel spaceSoundModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent, GameObject mainEventObject) { }

	public override void Update() { }

}

