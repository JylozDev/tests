namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityViewAnimationUpdater : IStoppedUpdater
{
	private readonly AccessEntityModel _accessEntityModel; //Field offset: 0x10
	private readonly AccessEntityView _view; //Field offset: 0x18
	private readonly AccessEntitySoundEnumViewDescriptions _soundViewDescriptions; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly HashSet<Event> _activeLoopEvents; //Field offset: 0x30
	private bool _wasGettingAccess; //Field offset: 0x38
	private bool _wasHasAccess; //Field offset: 0x39

	public AccessEntityViewAnimationUpdater(AccessEntityModel accessEntityModel, AccessEntityView view, AccessEntitySoundEnumViewDescriptions soundViewDescriptions, INow now, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	private void OnSoundEventPosted(string eventKey) { }

	private void OnSoundEventStopped(string eventKey) { }

	public override void Stop() { }

	private void StopLoopEvents() { }

	public override void Update() { }

}

