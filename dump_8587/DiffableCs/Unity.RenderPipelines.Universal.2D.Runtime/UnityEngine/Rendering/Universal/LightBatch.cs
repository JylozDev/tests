namespace UnityEngine.Rendering.Universal;

internal class LightBatch
{
	private static readonly ProfilingSampler profilingDrawBatched; //Field offset: 0x0
	private static readonly int k_BufferOffset; //Field offset: 0x8
	private static int sBatchIndexCounter; //Field offset: 0xC
	private Int32[] subsets; //Field offset: 0x10
	private Mesh[] lightMeshes; //Field offset: 0x18
	private Matrix4x4[] matrices; //Field offset: 0x20
	private LightBuffer[] lightBuffer; //Field offset: 0x28
	private Light2D cachedLight; //Field offset: 0x30
	private Material cachedMaterial; //Field offset: 0x38
	private int hashCode; //Field offset: 0x40
	private int lightCount; //Field offset: 0x44
	private int maxIndex; //Field offset: 0x48
	private int batchCount; //Field offset: 0x4C
	private int activeCount; //Field offset: 0x50

	private static int batchLightMod
	{
		private get { } //Length: 78
	}

	private static float batchRunningIndex
	{
		private get { } //Length: 160
	}

	internal static int batchSlotIndex
	{
		internal get { } //Length: 280
	}

	internal GraphicsBuffer graphicsBuffer
	{
		internal get { } //Length: 430
	}

	public static bool isBatchingSupported
	{
		 get { } //Length: 3
	}

	internal NativeArray<Int32> lightMarker
	{
		internal get { } //Length: 270
	}

	internal NativeArray<PerLight2D> nativeBuffer
	{
		internal get { } //Length: 270
	}

	private static LightBatch() { }

	public LightBatch() { }

	internal bool AddBatch(Light2D light, Material material, Matrix4x4 mat, Mesh mesh, int subset, int lightHash, int index) { }

	internal bool CanBatch(Light2D light, Material material, int index, out int lightHash) { }

	internal void Flush(RasterCommandBuffer cmd) { }

	private static int get_batchLightMod() { }

	private static float get_batchRunningIndex() { }

	internal static int get_batchSlotIndex() { }

	internal GraphicsBuffer get_graphicsBuffer() { }

	public static bool get_isBatchingSupported() { }

	internal NativeArray<Int32> get_lightMarker() { }

	internal NativeArray<PerLight2D> get_nativeBuffer() { }

	internal static float GetBatchColor() { }

	internal static int GetBatchSlotIndex(float channelColor) { }

	internal PerLight2D GetLight(int index) { }

	private static int Hash(Light2D light, Material material) { }

	private void OnAssemblyReload() { }

	internal void Reset() { }

	private void ResetInternals() { }

	private void SetBuffer() { }

	internal void SetLight(int index, PerLight2D light) { }

	internal int SlotIndex(int x) { }

	private void Validate() { }

}

