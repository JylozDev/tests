namespace Game.Battle.BattleDebug.DebugId.Updaters;

public class DebugDrawPointUpdater : IUpdater
{
	private readonly Color _color; //Field offset: 0x10
	private readonly List<IPositionModel> _positions; //Field offset: 0x20
	private readonly List<Vector3> _vectors; //Field offset: 0x28

	public DebugDrawPointUpdater(Vector3 vector) { }

	public DebugDrawPointUpdater(Color color, Vector3 vector) { }

	public DebugDrawPointUpdater(IPositionModel position) { }

	public DebugDrawPointUpdater(Color color, IPositionModel position) { }

	public DebugDrawPointUpdater(IEnumerable<IPositionModel> positions = null, IEnumerable<Vector3> vectors = null) { }

	public DebugDrawPointUpdater(Color color, IEnumerable<IPositionModel> positions = null, IEnumerable<Vector3> vectors = null) { }

	public override void Update() { }

}

