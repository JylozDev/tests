namespace Models.Timeline;

public static class TimelineSnapshots
{

	public static void Add(TimelineSnapshotsData<T> snapshotsData, long tickIndex, long stateTs, bool isWarped, in T data) { }

	private static void AssertEmpty(TimelineSnapshotsData<T> snapshotsData, long data) { }

	private static void AssertInterpolationTime(float t) { }

	private static void AssertTickIndexOutOfRange(TimelineSnapshotsData<T> snapshotsData, long tickIndex) { }

	private static void AssertTsOutOfRange(TimelineSnapshotsData<T> snapshotsData, long ts) { }

	private static void AssertWrongTicksOrder(TimelineSnapshotsData<T> snapshotsData, long tickIndex) { }

	private static void AssertWrongTsOrder(TimelineSnapshotsData<T> snapshotsData, long ts) { }

	public static TimelineSnapshotsData<T> BuildData(int capacity = 32) { }

	public static void ClearData(TimelineSnapshotsData<T> data) { }

	public static void ClearOld(TimelineSnapshotsData<T> snapshotsData, long oldestPossibleTickIndex) { }

	public static int Count(TimelineSnapshotsData<T> snapshotsData) { }

	private static void FindPointersForInterpolationByTickIndex(TimelineSnapshotsData<T> snapshotsData, long tickIndex, out int sourcePointer, out int targetPointer) { }

	private static void FindPointersForInterpolationByTs(TimelineSnapshotsData<T> snapshotsData, long ts, out int sourcePointer, out int targetPointer) { }

	public static void GetSnapshotByTickIndex(TimelineSnapshotsData<T> snapshotsData, long tickIndex, Interpolation<T> interpolation, out T result) { }

	public static void GetSnapshotByTs(TimelineSnapshotsData<T> snapshotsData, long ts, Interpolation<T> interpolation, out T result) { }

	public static bool IsEmpty(TimelineSnapshotsData<T> snapshotsData) { }

	public static long LatestSnapshotStateTs(TimelineSnapshotsData<T> snapshotsData) { }

	public static long LatestSnapshotTickIndex(TimelineSnapshotsData<T> snapshotsData) { }

	public static long OldestSnapshotStateTs(TimelineSnapshotsData<T> snapshotsData) { }

	public static long OldestSnapshotTickIndex(TimelineSnapshotsData<T> snapshotsData) { }

	private static int PointerToLatestSnapshot(TimelineSnapshotsData<T> snapshotsData) { }

}

