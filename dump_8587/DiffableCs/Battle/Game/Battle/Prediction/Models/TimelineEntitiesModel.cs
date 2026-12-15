namespace Game.Battle.Prediction.Models;

public class TimelineEntitiesModel
{
	private int _entitiesCount; //Field offset: 0x10
	private TimelineEntityData[] _entities; //Field offset: 0x18
	private readonly Dictionary<Int32, Int32> _entityIdToIndex; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 95
	}

	public TimelineEntitiesModel(int capacity = 16) { }

	public void Add(int entityId, float maxSpeed, float radius, in Vector3 position, TimelineTimeOffsetTargetModel timeOffsetTarget, TimelineTimeOffsetModel timeOffset, long latestSnapshotStateTs) { }

	public void Clear() { }

	public TimelineEntityData Get(int index) { }

	public int get_Count() { }

	public bool TryGetEntityIndex(int entityId, out int index) { }

}

