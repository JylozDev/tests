namespace Game.Battle.EntityModel.Door;

public class DoorBreakableColliderEntityViewUpdater : IStoppedUpdater
{
	private readonly int _animatedGlassTime; //Field offset: 0x10
	private readonly DoorBreakableColliderModel _breakableColliderServerModel; //Field offset: 0x18
	private readonly BreakableColliderHitsModel<DoorBreakableColliderDescription> _breakableColliderHitsServerModel; //Field offset: 0x20
	private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions; //Field offset: 0x28
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x30
	private readonly BreakableColliderView _view; //Field offset: 0x38
	private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animatedGlass; //Field offset: 0x40
	private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animatedGlassFrame; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private IDisposableContent<CompositeBreakableAnimationView> _animatedGlassDisposable; //Field offset: 0x58
	private IDisposableContent<CompositeBreakableAnimationView> _animatedGlassFrameDisposable; //Field offset: 0x60
	private readonly bool _hasGlass; //Field offset: 0x68
	private readonly Event _breakSound; //Field offset: 0x70
	private bool _isBroken; //Field offset: 0x78
	private bool _isMoving; //Field offset: 0x79
	private bool _isStoppedUpdate; //Field offset: 0x7A
	private long _startTime; //Field offset: 0x80

	public DoorBreakableColliderEntityViewUpdater(DoorBreakableColliderModel breakableColliderServerModel, BreakableColliderHitsModel<DoorBreakableColliderDescription> breakableColliderHitsServerModel, DoorViewDescriptions doorViewDescriptions, DoorPartView doorPartView, DoorViewDescription doorViewDescription, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private void DisposeGlass() { }

	private void DisposeGlassFrame() { }

	public override void Stop() { }

	public override void Update() { }

}

