namespace Game.Battle.Target;

public class RefreshDynamicInteractAreaPositionUpdater : IDisposableUpdater, IUpdater, IDisposable
{
	private readonly RegularGrid _regularGrid; //Field offset: 0x10
	private readonly Dictionary<Int32, InteractAreasTargetObject> _obbsByGridId; //Field offset: 0x18
	private readonly HashSet<InteractAreasTargetObject> _areasNearToPlayer; //Field offset: 0x20
	private readonly IPositionModel _positionModel; //Field offset: 0x28
	private readonly int _gridId; //Field offset: 0x30
	private float _x; //Field offset: 0x34
	private float _z; //Field offset: 0x38

	public RefreshDynamicInteractAreaPositionUpdater(InteractAreasNearPlayerModel nearModel, InteractAreasTargetObject targetObject) { }

	public override void Dispose() { }

	public override void Update() { }

}

