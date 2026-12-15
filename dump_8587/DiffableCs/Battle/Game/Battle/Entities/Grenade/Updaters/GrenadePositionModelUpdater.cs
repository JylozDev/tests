namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadePositionModelUpdater : UpdaterPoolItem, IUpdater
{
	private SetMovementModel _setMovement; //Field offset: 0x20
	private GrenadeDrawTsModel _drawTsModel; //Field offset: 0x28
	private GrenadeDataInterpolationModel _interpolationModel; //Field offset: 0x30
	private GrenadeSynchronizePositionWithOwnerModel _synchronize; //Field offset: 0x38
	private GrenadeViewDescriptions _grenadeViewDescriptions; //Field offset: 0x40

	public GrenadePositionModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadePositionModelUpdater Init(SetMovementModel setMovement, GrenadeDrawTsModel drawTsModel, GrenadeDataInterpolationModel interpolationModel, GrenadeSynchronizePositionWithOwnerModel synchronize, GrenadeViewDescriptions grenadeViewDescriptions) { }

	protected virtual void OnUpdate() { }

}

