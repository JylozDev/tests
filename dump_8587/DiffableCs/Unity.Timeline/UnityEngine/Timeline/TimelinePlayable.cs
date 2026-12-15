namespace UnityEngine.Timeline;

public class TimelinePlayable : PlayableBehaviour
{
	[IsReadOnly]
	private struct TrackCacheManager : IDisposable
	{
		public readonly HashSet<AnimationTrack> trackCache; //Field offset: 0x0

		public TrackCacheManager(HashSet<AnimationTrack> cache, IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

		public override void Dispose() { }

		private void GetTrackAssetsFromRuntimeElements(IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

	}

	private static readonly ProfilerMarker k_CreateTimelineGraphMarker; //Field offset: 0x0
	private static readonly ProfilerMarker k_CreateTimelineTrackMarker; //Field offset: 0x8
	private static readonly ProfilerMarker k_CreateTimelineTrackOutputsMarker; //Field offset: 0x10
	private static readonly ProfilerMarker m_findActiveClipsMarker; //Field offset: 0x18
	private static readonly ProfilerMarker m_SetClipsLocalTimeMarker; //Field offset: 0x20
	internal static bool muteAudioScrubbing; //Field offset: 0x28
	private IntervalTree<RuntimeElement> m_IntervalTree; //Field offset: 0x10
	private List<RuntimeElement> m_ActiveClips; //Field offset: 0x18
	private List<RuntimeElement> m_CurrentListOfActiveClips; //Field offset: 0x20
	private int m_ActiveBit; //Field offset: 0x28
	private Dictionary<TrackAsset, Playable> m_PlayableCache; //Field offset: 0x30
	private readonly Dictionary<AnimationTrack, List`1<ITimelineEvaluateCallback>> m_EvaluateCallbacks; //Field offset: 0x38
	private readonly List<ITimelineEvaluateCallback> m_AlwaysEvaluateCallbacks; //Field offset: 0x40
	private readonly HashSet<ITimelineEvaluateCallback> m_ForceEvaluateNextEvaluate; //Field offset: 0x48
	private readonly HashSet<ITimelineEvaluateCallback> m_InvokedThisFrame; //Field offset: 0x50
	private readonly HashSet<AnimationTrack> m_ActiveTracksToEvaluateCache; //Field offset: 0x58

	private static TimelinePlayable() { }

	public TimelinePlayable() { }

	private void AddEvaluateCallback(AnimationTrack track, ITimelineEvaluateCallback callback) { }

	private void AddOutputWeightProcessor(AnimationTrack track, AnimationPlayableOutput animOutput) { }

	private void AddPlayableOutputCallbacks(AnimationTrack track, PlayableOutput playableOutput) { }

	private void CacheTrack(TrackAsset track, Playable playable) { }

	public void Compile(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	private void CompileTrackList(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool createOutputs) { }

	public static ScriptPlayable<TimelinePlayable> Create(PlayableGraph graph, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs) { }

	private void CreateTrackOutput(PlayableGraph graph, TrackAsset track, GameObject go, Playable playable, int port) { }

	private Playable CreateTrackPlayable(PlayableGraph graph, Playable timelinePlayable, TrackAsset track, GameObject go, bool createOutputs) { }

	private void Evaluate(Playable playable, FrameData frameData) { }

	private static void ForAOTCompilationOnly() { }

	private void InvokeOutputCallbacks(IReadOnlyList<RuntimeElement> activeRuntimeElements) { }

	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	private bool TryGetCallbackList(AnimationTrack track, out List<ITimelineEvaluateCallback>& list) { }

}

