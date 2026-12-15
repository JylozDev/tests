namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeSmokescreenUpdater : UpdaterPoolItem, IUpdater
{
	private const float _millisecondsToSeconds = 0,001; //Field offset: 0x0
	private const float _smokeMainFadeoutCompensation = 2; //Field offset: 0x0
	private GrenadeDataInterpolationModel _grenadeDataInterpolationModel; //Field offset: 0x20
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x28
	private GrenadeViewDescription _grenadeViewDescription; //Field offset: 0x30
	private GrenadeDescription _grenadeDescription; //Field offset: 0x38
	private ParticleSpawner _particleSpawner; //Field offset: 0x40
	private IMovementModel _positionModel; //Field offset: 0x48
	private INow _now; //Field offset: 0x50
	private IDisposableContent<AerosolGrenadeVfxView> _smokescreen; //Field offset: 0x58
	private bool _isTriggered; //Field offset: 0x60

	public GrenadeSmokescreenUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeSmokescreenUpdater Init(GrenadeModel server, GrenadeClientModel client, GrenadeViewDescriptions grenadeViewDescriptions, GrenadeViewDescription grenadeViewDescription, ParticleSpawner particleSpawner, INow now) { }

	protected virtual void OnUpdate() { }

}

