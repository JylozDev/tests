namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderViewUpdater : IStoppedUpdater
{
	private readonly BreakableColliderView _view; //Field offset: 0x10
	private readonly int _index; //Field offset: 0x18
	private readonly int _animatedTime; //Field offset: 0x1C
	private readonly BreakableColliderSetEntityModel _entityModel; //Field offset: 0x20
	private readonly BreakableColliderHitTypeViewDescriptions _breakableColliderHitTypeViewDescriptions; //Field offset: 0x28
	private readonly BreakableColliderViewDescription _viewDescription; //Field offset: 0x30
	private readonly ParticleSpawner _particleSpawner; //Field offset: 0x38
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x40
	private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _animation; //Field offset: 0x48
	private readonly PooledLoadedComponentContent<CompositeBreakableAnimationView> _postAnimation; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private IDisposableContent<CompositeBreakableAnimationView> _animationDisposable; //Field offset: 0x60
	private IDisposableContent<CompositeBreakableAnimationView> _postAnimationDisposable; //Field offset: 0x68
	private readonly BreakableColliderModel _breakableColliderServerModel; //Field offset: 0x70
	private readonly BreakableColliderHitsModel<LocationBreakableColliderDescription> _breakableColliderHitsServerModel; //Field offset: 0x78
	private bool _isBroken; //Field offset: 0x80
	private bool _hasCollisionWithVehicle; //Field offset: 0x81
	private bool _isExistData; //Field offset: 0x82
	private bool _isStoppedUpdate; //Field offset: 0x83
	private long _startTime; //Field offset: 0x88

	public BreakableColliderViewUpdater(BreakableColliderView view, int index, BreakableColliderSetEntityModel entityModel, LocationBreakableColliderDescription description, BreakableColliderViewDescriptions breakableColliderViewDescriptions, BreakableColliderHitTypeViewDescriptions breakableColliderHitTypeViewDescriptions, ParticleSpawner particleSpawner, PingMarkerCollidersModel pingMarkerCollidersModel, SoundEmitter soundEmitter, INow now, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private void DisposeAnimation() { }

	private void DisposePostAnimation() { }

	public override void Stop() { }

	public override void Update() { }

}

