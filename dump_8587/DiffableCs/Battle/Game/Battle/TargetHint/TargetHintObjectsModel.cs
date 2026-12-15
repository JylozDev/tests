namespace Game.Battle.TargetHint;

public class TargetHintObjectsModel
{
	private const int _colliders3DGridCellSize = 30; //Field offset: 0x0
	public readonly List<ITargetObject> HintsAdded; //Field offset: 0x10
	public readonly List<ITargetObject> HintsRemoved; //Field offset: 0x18
	public readonly Dictionary<ITargetObject, HintParamsModel> HintParameters; //Field offset: 0x20
	public readonly HashSet<Collider> TargetHintBlockingGlasses; //Field offset: 0x28
	private readonly RegularGrid _regularGrid; //Field offset: 0x30
	private readonly Dictionary<ITargetObject, Int32> _dynamicObjects; //Field offset: 0x38
	private readonly Dictionary<Int32, ITargetObject> _targetHintIndexes; //Field offset: 0x40
	private readonly List<Int32> _activeIndexes; //Field offset: 0x48
	private readonly Dictionary<ITargetObject, Int32> _targetObjectToIndex; //Field offset: 0x50
	private int _indexCounter; //Field offset: 0x58

	public TargetHintObjectsModel(LocationSpatialDescription spatialProperties) { }

	public void Add(ITargetObject targetObject) { }

	public void AddHint(ITargetObject targetObject, HintParamsModel hintParamsModel) { }

	private void AddTargetObject(ITargetObject targetObject, bool isDynamic) { }

	public void AddWithDynamicRegularGridPosition(ITargetObject targetObject) { }

	public void Clear() { }

	public bool ContainsTargetObject(ITargetObject targetObject) { }

	public void GetClosestTargetHints(Vector3 position, List<ITargetObject> results) { }

	private int GetOrCreateTargetObjectIndex(ITargetObject targetObject) { }

	public void Remove(ITargetObject targetObject) { }

	public void RemoveHint(ITargetObject targetObject) { }

}

