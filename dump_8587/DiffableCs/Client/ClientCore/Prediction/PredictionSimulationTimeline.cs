namespace ClientCore.Prediction;

public static class PredictionSimulationTimeline
{

	private static void AssertEmptyTimeline(TimelineSnapshotsData<T> snapshots) { }

	private static void AssertExtrapolationRange(TimelineSnapshotsData<T> snapshots, long tickIndex) { }

	private static void AssertLatestStateContainsDataForTickIndex(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex) { }

	private static void AssertNewExtrapolation(TimelineExtrapolationsData<T> extrapolations, long tickIndex, long subTickIndex, long stateTs) { }

	private static void AssertTsOutOfRange(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts) { }

	public static void GetLatestStateForTickIndex(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex, Interpolation<T> interpolation, out T result) { }

	public static void GetStateForTs(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts, Interpolation<T> interpolation, out T result) { }

	public static bool HasDataForTs(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long ts) { }

	public static void UpdateState(TimelineSnapshotsData<T> snapshots, TimelineExtrapolationsData<T> extrapolations, long tickIndex, long subTickIndex, long stateTs, in T data) { }

}

