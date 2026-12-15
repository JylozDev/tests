namespace Game.Battle.GrenadeExplosion;

public class GrenadesFlashExplosionModelUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadesExplosionsModel _grenadesExplosionsModel; //Field offset: 0x20
	private ClientGrenadeTriggerModel _grenadeTriggerModel; //Field offset: 0x28
	private SetMovementModel _movementModel; //Field offset: 0x30

	public GrenadesFlashExplosionModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadesFlashExplosionModelUpdater Init(GrenadesExplosionsModel grenadesExplosionsModel, ClientGrenadeTriggerModel grenadeTriggerModel, SetMovementModel movementModel) { }

	protected virtual void OnUpdate() { }

}

