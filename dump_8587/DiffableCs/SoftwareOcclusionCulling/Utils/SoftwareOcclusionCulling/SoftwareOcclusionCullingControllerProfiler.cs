namespace Utils.SoftwareOcclusionCulling;

internal sealed class SoftwareOcclusionCullingControllerProfiler
{
	[IsReadOnly]
	internal struct Measurement : IDisposable
	{
		private readonly SoftwareOcclusionCullingControllerProfiler _profiler; //Field offset: 0x0
		private readonly long _startTimestamp; //Field offset: 0x8

		internal Measurement(SoftwareOcclusionCullingControllerProfiler profiler, long startTimestamp) { }

		public override void Dispose() { }

	}

	private const double _bucketSizeMilliseconds = 0,1; //Field offset: 0x0
	private readonly string _name; //Field offset: 0x10
	private readonly Dictionary<Int32, Int64> _buckets; //Field offset: 0x18
	private int _startFrame; //Field offset: 0x20
	private int _currentFrame; //Field offset: 0x24
	private long _currentFrameTicks; //Field offset: 0x28
	private long _profiledFramesCount; //Field offset: 0x30
	private bool _started; //Field offset: 0x38
	private bool _resultsLogged; //Field offset: 0x39

	public SoftwareOcclusionCullingControllerProfiler(string name) { }

	private void AddFramesToBucket(int bucketId, long framesCount) { }

	private void FlushCurrentFrame() { }

	public void LogResults() { }

	public Measurement Measure() { }

	private void RecordDuration(long startTimestamp) { }

	public void RecordDurationTicks(long durationTicks) { }

	public void Start() { }

}

