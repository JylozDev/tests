namespace Game.Battle.Entities.BreachEntity;

public class BlockRaidMarker3DUpdater : Marker3DUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly Marker3DBlockRaidModel _model; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Marker3DViewDescription _viewDescription; //Field offset: 0x30
	private readonly IconBlockRaidMarker3DView _view; //Field offset: 0x38

	public BlockRaidMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DBlockRaidModel model, IconBlockRaidMarker3DView view, INow now, BattleScreenContent screenContent) { }

	protected virtual void UpdateData() { }

	protected virtual void UpdateVisibility(out bool isActuallyVisible) { }

}

