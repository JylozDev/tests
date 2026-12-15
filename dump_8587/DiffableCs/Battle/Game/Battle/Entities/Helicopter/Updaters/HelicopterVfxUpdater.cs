namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterVfxUpdater : IUpdater
{
	private readonly HelicopterEngineClientModel _helicopterEngineClientModel; //Field offset: 0x10
	private readonly HelicopterModel _helicopterModel; //Field offset: 0x18
	private readonly HelicopterViewDescriptions _helicopterViewDescriptions; //Field offset: 0x20
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x28
	private readonly RaycastModel _raycastModel; //Field offset: 0x30
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x38
	private readonly Transform _landingEffectPoint; //Field offset: 0x40
	private IDisposableContent<ParticleSystem> _vfx; //Field offset: 0x48
	private byte _lastSurfaceType; //Field offset: 0x50

	public HelicopterVfxUpdater(HelicopterEngineClientModel helicopterEngineClientModel, HelicopterModel helicopterModel, HelicopterViewDescriptions helicopterViewDescriptions, Transform landingEffectPoint, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

