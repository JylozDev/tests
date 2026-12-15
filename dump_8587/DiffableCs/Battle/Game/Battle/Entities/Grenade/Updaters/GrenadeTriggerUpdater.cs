namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeTriggerUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDataInterpolationModel _interpolationModel; //Field offset: 0x20
	private ClientGrenadeTriggerModel _trigger; //Field offset: 0x28
	private INow _now; //Field offset: 0x30

	public GrenadeTriggerUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeTriggerUpdater Init(GrenadeDataInterpolationModel interpolationModel, ClientGrenadeTriggerModel trigger, INow now) { }

	protected virtual void OnUpdate() { }

}

