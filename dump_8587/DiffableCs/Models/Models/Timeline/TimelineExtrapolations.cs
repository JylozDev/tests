namespace Models.Timeline;

public static class TimelineExtrapolations
{
	private const int _baseSnapshotDataPointer = 0; //Field offset: 0x0
	private const int _subTicksMaxCount = 3; //Field offset: 0x0

	public static void Add(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, in T data) { }

	private static void AddSubTick(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, in T data) { }

	private static void AddTick(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, long stateTs, in T data) { }

	private static void AssertAddNextDataStateTs(TimelineExtrapolationsData<T> extrapolationsData, long stateTs) { }

	private static void AssertAddSubTickLimit(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) { }

	private static void AssertAddTickIndex(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) { }

	private static void AssertExistExtrapolation(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) { }

	private static void AssertExtrapolationNotStarted(TimelineExtrapolationsData<T> extrapolationsData) { }

	private static void AssertExtrapolationTs(TimelineExtrapolationsData<T> extrapolationsData, long ts) { }

	private static void AssertSubDataIndex(long index, int count) { }

	public static long BaseSnapshotStateTs(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static long BaseSnapshotTickIndex(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static TimelineExtrapolationsData<T> BuildData(int capacity = 32) { }

	private static int CalculateDataCapacityByTicksCapacity(int capacity) { }

	public static void ClearData(TimelineExtrapolationsData<T> data) { }

	public static int Count(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static void GetExtrapolationByTs(TimelineExtrapolationsData<T> extrapolationsData, long ts, Interpolation<T> interpolation, out T result) { }

	public static T GetLatestExtrapolationAtTickIndex(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) { }

	private static T GetLatestExtrapolationDataForTick(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data) { }

	private static TimelineInternalData GetLatestExtrapolationInternalDataForTick(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data) { }

	public static int GetSubTickCountForTickIndex(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex) { }

	private static T GetSubTickExtrapolationDataForExtrapolationTickByIndex(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data, long subTickIndex) { }

	private static TimelineInternalData GetSubTickExtrapolationInternalDataForExtrapolationTickByIndex(TimelineExtrapolationsData<T> extrapolationsData, ref TimelineExtrapolationTickData data, long subTickIndex) { }

	public static bool IsEmpty(TimelineExtrapolationsData<T> extrapolationsData) { }

	private static TimelineInternalData LatestExtrapolationInternalData(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static long LatestExtrapolationStateTs(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static long LatestExtrapolationSubTickIndex(TimelineExtrapolationsData<T> extrapolationsData) { }

	private static TimelineExtrapolationTickData LatestExtrapolationTickData(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static long LatestExtrapolationTickIndex(TimelineExtrapolationsData<T> extrapolationsData) { }

	public static void Restart(TimelineExtrapolationsData<T> extrapolationsData, long tickIndex, in T data) { }

	public static void StartNewExtrapolation(TimelineExtrapolationsData<T> extrapolationsData, long baseSnapshotTickIndex, long baseSnapshotStateTs, in T baseSnapshotData) { }

}

