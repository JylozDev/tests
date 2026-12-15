namespace Utils.LightProbesManager;

public class LightProbesManagerData
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public LightProbesManagerData <>4__this; //Field offset: 0x10
		public LightProbeReceiver lightProbeReceiver; //Field offset: 0x18

		public <>c__DisplayClass17_0() { }

		internal void <Register>b__0() { }

	}

	private readonly Action<LightProbeReceiver> _registerLightProbeReceiver; //Field offset: 0x10
	public readonly Dictionary<LightProbeReceiver, Int32> LightProbeReceiverToArrayId; //Field offset: 0x18
	public readonly Dictionary<Int32, LightProbeReceiver> ArrayIdToLightProbeReceiver; //Field offset: 0x20
	public NativeArray<OrientedBoundingBox> Rooms; //Field offset: 0x28
	public TransformAccessArray LightProbeReceiversTransforms; //Field offset: 0x38
	public NativeList<LightProbeReceiverData> LightProbeReceiverDatas; //Field offset: 0x40
	public NativeList<LightProbeChange> LightProbeChanges; //Field offset: 0x48
	public NativeArray<LightAndOcclusionProbeData> LightAndOcclusionProbesDatas; //Field offset: 0x50
	[CompilerGenerated]
	private GraphicsBuffer <LightAndOcclusionProbesDataGraphicsBuffer>k__BackingField; //Field offset: 0x60
	public bool NeedToUpdateGraphicsBuffer; //Field offset: 0x68
	private GraphicsBuffer _oldBoundLightAndOcclusionProbesDataGraphicsBuffer; //Field offset: 0x70
	private readonly Dictionary<LightProbeReceiver, Action> _lightProbeReceiverToOnMaterialsUpdated; //Field offset: 0x78
	private readonly HashSet<LightProbeReceiver> _lightProbeReceiversWaitingForData; //Field offset: 0x80

	public private GraphicsBuffer LightAndOcclusionProbesDataGraphicsBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LightProbesManagerData(int initialLightProbesReceiversCapacity, OrientedBoundingBoxData[] roomsObBsDatas, Action<LightProbeReceiver> registerLightProbeReceiver) { }

	private static GraphicsBuffer CreateLightAndOcclusionProbesDataGraphicsBuffer(int capacity) { }

	public void Dispose(JobHandle jobHandle) { }

	private void EnsureLightProbesReceiversCapacity(int requiredCapacity) { }

	[CompilerGenerated]
	public GraphicsBuffer get_LightAndOcclusionProbesDataGraphicsBuffer() { }

	public void MarkLightProbeReceiverDataReady(LightProbeReceiver lightProbeReceiver) { }

	public void Register(LightProbeReceiver lightProbeReceiver) { }

	public void ReleaseOldBufferIfNeeded() { }

	[CompilerGenerated]
	private void set_LightAndOcclusionProbesDataGraphicsBuffer(GraphicsBuffer value) { }

	public void Unregister(LightProbeReceiver lightProbeReceiver) { }

}

