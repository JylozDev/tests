namespace Game.Battle.Entities.SecurityAlarm.Models;

public class BattleAlarmMarkersModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "startTs", "endTs"})]
	private readonly Dictionary<Int32, ValueTuple`3<Vector3, Int64, Int64>> _alarmsByEntityId; //Field offset: 0x10
	private readonly HashSet<Vector3> _dirtyPositions; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "startTs", "endTs"})]
	private readonly Dictionary<Int32, ValueTuple`3<Vector3, Int64, Int64>> <AlarmsByEntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<Vector3> <DirtyPositions>k__BackingField; //Field offset: 0x28

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "startTs", "endTs"})]
	public Dictionary<Int32, ValueTuple`3<Vector3, Int64, Int64>> AlarmsByEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Vector3> DirtyPositions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleAlarmMarkersModel() { }

	public void AddByEntity(int entityId, Vector3 position, long startTs, long endTs) { }

	public void ClearDirty() { }

	[CompilerGenerated]
	public Dictionary<Int32, ValueTuple`3<Vector3, Int64, Int64>> get_AlarmsByEntityId() { }

	[CompilerGenerated]
	public HashSet<Vector3> get_DirtyPositions() { }

	public void RemoveByEntity(int entityId) { }

}

