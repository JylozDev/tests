namespace Game.Battle.EntityModel.Player.Debug;

public class DebugReplicationGridUpdater : IUpdater
{
	private const float _detailedGridDuration = 2; //Field offset: 0x0
	private const float _duration = 0,03; //Field offset: 0x0
	private const float _height = 10; //Field offset: 0x0
	private readonly bool _drawDetailedGrid; //Field offset: 0x10
	private readonly ITransformModel _transform; //Field offset: 0x18
	private readonly DebugReplicationGridView _view; //Field offset: 0x20
	private readonly IRegularGrids _grids; //Field offset: 0x28
	private readonly LocationReplicationGridDescription _locationReplicationGridDescription; //Field offset: 0x30
	private float _ts; //Field offset: 0x38

	public DebugReplicationGridUpdater(BattleCharacterModel model, LocationDescription location, IReplicationGridLayers replicationGridLayers, GameObject parent, bool drawDetailedGrid = false) { }

	private void DrawAllGridCells(IRegularGrid grid) { }

	private void DrawGrid(ReplicationGridLayer replicationGridLayer) { }

	private void DrawGridCellsInRadius(IRegularGrid grid, int xIndex, int yIndex, int radius, Color color) { }

	private bool TryGetSelectedGrid(out ReplicationGridLayer layer) { }

	public override void Update() { }

}

