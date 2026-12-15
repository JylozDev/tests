namespace Game.Battle.Entities.PlotLoot;

public class PlotLootPositionViewUpdater : IUpdater
{
	private readonly IPositionModel _positionModel; //Field offset: 0x10
	private readonly BuildingLootView _view; //Field offset: 0x18
	private Vector3 _position; //Field offset: 0x20

	public PlotLootPositionViewUpdater(IPositionModel positionModel, BuildingLootView view) { }

	public override void Update() { }

}

