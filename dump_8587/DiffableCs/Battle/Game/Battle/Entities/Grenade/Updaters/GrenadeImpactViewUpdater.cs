namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeImpactViewUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeCollisionPointModel _grenadeCollisionPointModel; //Field offset: 0x20
	private GrenadeDataInterpolationModel _dataInterpolationModel; //Field offset: 0x28
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x30
	private GrenadeViewDescription _grenadeViewDescription; //Field offset: 0x38
	private ClientGrenadeTriggerModel _grenadeTriggerModel; //Field offset: 0x40
	private ParticleSpawner _particleSpawner; //Field offset: 0x48
	private SetMovementModel _positionModel; //Field offset: 0x50
	private GameObject _soundEmitter; //Field offset: 0x58

	public GrenadeImpactViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeImpactViewUpdater Init(GrenadeModel grenade, GrenadeClientModel client, ParticleSpawner particleSpawner, GrenadeViewDescriptions grenadeViewDescriptions, GameObject soundEmitter) { }

	protected virtual void OnUpdate() { }

	private void PlayImpact(IComponentInstantiateContent<ParticleSystem> impactVfxTemplate, Event impactSfxEvent) { }

}

