namespace UnityEngine.Rendering;

[BurstCompile]
internal struct CullingJob : IJobParallelFor
{
	private enum CrossFadeType : int
	{
		kDisabled = 0,
		kCrossFadeOut = 1,
		kCrossFadeIn = 2,
		kVisible = 3,
	}

	public const int k_BatchSize = 32; //Field offset: 0x0
	private const float k_SmallMeshTransitionWidth = 0,1; //Field offset: 0x0
	private const uint k_InvalidCrossFadeAndLevel = 4294967295; //Field offset: 0x0
	public const uint k_LODFadeIsSpeedTree = 256; //Field offset: 0x0
	public const uint k_LODFadeZeroPacked = 127; //Field offset: 0x0
	private const uint k_VisibilityMaskNotVisible = 0; //Field offset: 0x0
	public const uint k_MeshLodCrossfadeBits = 192; //Field offset: 0x0
	public const uint k_MeshLodCrossfadeSignBit = 128; //Field offset: 0x0
	public const uint k_MeshLodCrossfadeActive = 64; //Field offset: 0x0
	public const uint k_LODFadeOff = 255; //Field offset: 0x0
	[ReadOnly]
	public BinningConfig binningConfig; //Field offset: 0x0
	[ReadOnly]
	public BatchCullingViewType viewType; //Field offset: 0x8
	[ReadOnly]
	public float3 cameraPosition; //Field offset: 0xC
	[ReadOnly]
	public float sqrMeshLodSelectionConstant; //Field offset: 0x18
	[ReadOnly]
	public float sqrScreenRelativeMetric; //Field offset: 0x1C
	[ReadOnly]
	public float minScreenRelativeHeight; //Field offset: 0x20
	[ReadOnly]
	public bool isOrtho; //Field offset: 0x24
	[ReadOnly]
	public bool cullLightmappedShadowCasters; //Field offset: 0x25
	[ReadOnly]
	public int maxLOD; //Field offset: 0x28
	[ReadOnly]
	public uint cullingLayerMask; //Field offset: 0x2C
	[ReadOnly]
	public ulong sceneCullingMask; //Field offset: 0x30
	[ReadOnly]
	public bool animateCrossFades; //Field offset: 0x38
	[ReadOnly]
	public NativeArray<PlanePacket4> frustumPlanePackets; //Field offset: 0x40
	[ReadOnly]
	public NativeArray<SplitInfo> frustumSplitInfos; //Field offset: 0x50
	[ReadOnly]
	public NativeArray<Plane> lightFacingFrustumPlanes; //Field offset: 0x60
	[ReadOnly]
	public NativeArray<SplitInfo> receiverSplitInfos; //Field offset: 0x70
	public float3x3 worldToLightSpaceRotation; //Field offset: 0x80
	[ReadOnly]
	public ReadOnly instanceData; //Field offset: 0xA8
	[ReadOnly]
	public ReadOnly sharedInstanceData; //Field offset: 0x190
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[ReadOnly]
	public NativeList<LODGroupCullingData> lodGroupCullingData; //Field offset: 0x240
	[NativeDisableUnsafePtrRestriction]
	[ReadOnly]
	public IntPtr occlusionBuffer; //Field offset: 0x248
	[NativeDisableContainerSafetyRestriction]
	public PerCameraInstanceDataArrays cameraInstanceData; //Field offset: 0x250
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Byte> rendererVisibilityMasks; //Field offset: 0x280
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Byte> rendererMeshLodSettings; //Field offset: 0x290
	[NativeDisableParallelForRestriction]
	[WriteOnly]
	public NativeArray<Byte> rendererCrossFadeValues; //Field offset: 0x2A0

	private uint CalculateLODVisibility(int instanceIndex, int sharedInstanceIndex, InstanceFlags instanceFlags) { }

	private uint CalculateVisibilityMask(int instanceIndex, int sharedInstanceIndex, InstanceFlags instanceFlags) { }

	private uint ComputeMeshLODCrossfade(int instanceIndex, ref uint meshLodLevel) { }

	private uint ComputeMeshLODLevel(int instanceIndex, int sharedInstanceIndex) { }

	private void EnforcePreviousFrameMeshLOD(int instanceIndex, ref uint meshLodLevel) { }

	public override void Execute(int instanceIndex) { }

	private static uint PackFloatToUint8(float percent) { }

}

