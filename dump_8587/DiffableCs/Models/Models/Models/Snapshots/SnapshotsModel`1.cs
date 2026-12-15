namespace Models.Models.Snapshots;

public class SnapshotsModel
{
	private readonly int _limit; //Field offset: 0x0
	private readonly Dictionary<Int64, Int32> _tickToArray; //Field offset: 0x0
	private readonly Int64[] _snapshotsTickIndex; //Field offset: 0x0
	private readonly T[] _snapshotsData; //Field offset: 0x0
	private int _arrayIndex; //Field offset: 0x0

	public SnapshotsModel`1(int limit, Func<T> build) { }

	public T Add(long tickIndex) { }

	private void SetArrayIndexToNext() { }

	public bool TryGet(long tickIndex, out T data) { }

}

