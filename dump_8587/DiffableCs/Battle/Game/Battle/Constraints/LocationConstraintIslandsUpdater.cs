namespace Game.Battle.Constraints;

public class LocationConstraintIslandsUpdater : IUpdater
{
	private readonly RegularGrid _regularGrid; //Field offset: 0x10
	private readonly ConstraintSolverData _constraintSolverData; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly float _radius; //Field offset: 0x28
	private readonly Dictionary<Int32, ConstraintIslandComponent> _constraintIslands; //Field offset: 0x30
	private readonly List<Int32> _regularGridQueryResult; //Field offset: 0x38
	private HashSet<Int32> _oldEnabledConstraintIslands; //Field offset: 0x40
	private HashSet<Int32> _newEnabledConstraintIslands; //Field offset: 0x48
	private int _playerCellX; //Field offset: 0x50
	private int _playerCellZ; //Field offset: 0x54

	public LocationConstraintIslandsUpdater(RegularGrid regularGrid, ConstraintSolverData constraintSolverData, IBattleEntitiesModel battleEntitiesModel, List<ConstraintIslandComponent> locationConstraintIslands, float radius) { }

	private void DisableConstraintIsland(int constraintIslandId) { }

	private void EnableConstraintIsland(int constraintIslandId) { }

	public override void Update() { }

}

