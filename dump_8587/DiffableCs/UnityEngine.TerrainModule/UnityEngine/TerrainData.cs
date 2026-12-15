namespace UnityEngine;

[NativeHeader("TerrainScriptingClasses.h")]
[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
[UsedByNativeCode]
public sealed class TerrainData : object
{
	private enum BoundaryValueType : int
	{
		MaxHeightmapRes = 0,
		MinDetailResPerPatch = 1,
		MaxDetailResPerPatch = 2,
		MaxDetailPatchCount = 3,
		MaxCoveragePerRes = 4,
		MinAlphamapRes = 5,
		MaxAlphamapRes = 6,
		MinBaseMapRes = 7,
		MaxBaseMapRes = 8,
	}

	internal static readonly int k_MaximumResolution; //Field offset: 0x0
	internal static readonly int k_MinimumDetailResolutionPerPatch; //Field offset: 0x4
	internal static readonly int k_MaximumDetailResolutionPerPatch; //Field offset: 0x8
	internal static readonly int k_MaximumDetailPatchCount; //Field offset: 0xC
	internal static readonly int k_MinimumAlphamapResolution; //Field offset: 0x10
	internal static readonly int k_MaximumAlphamapResolution; //Field offset: 0x14
	internal static readonly int k_MinimumBaseMapResolution; //Field offset: 0x18
	internal static readonly int k_MaximumBaseMapResolution; //Field offset: 0x1C

	public int heightmapResolution
	{
		 get { } //Length: 151
	}

	public Vector3 heightmapScale
	{
		[NativeName("GetHeightmap().GetScale")]
		 get { } //Length: 177
	}

	public RenderTexture heightmapTexture
	{
		[NativeName("GetHeightmap().GetHeightmapTexture")]
		 get { } //Length: 177
	}

	public int holesResolution
	{
		 get { } //Length: 153
	}

	private int internalHeightmapResolution
	{
		[NativeName("GetHeightmap().GetResolution")]
		private get { } //Length: 151
	}

	public Vector3 size
	{
		[NativeName("GetHeightmap().GetSize")]
		 get { } //Length: 177
	}

	public TreeInstance[] treeInstances
	{
		 get { } //Length: 9
	}

	public TreePrototype[] treePrototypes
	{
		[FreeFunction("TerrainDataScriptingInterface::GetTreePrototypes", HasExplicitThis = True)]
		 get { } //Length: 151
	}

	internal Terrain[] users
	{
		internal get { } //Length: 151
	}

	private static TerrainData() { }

	public int get_heightmapResolution() { }

	[NativeName("GetHeightmap().GetScale")]
	public Vector3 get_heightmapScale() { }

	private static void get_heightmapScale_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[NativeName("GetHeightmap().GetHeightmapTexture")]
	public RenderTexture get_heightmapTexture() { }

	private static IntPtr get_heightmapTexture_Injected(IntPtr _unity_self) { }

	public int get_holesResolution() { }

	[NativeName("GetHeightmap().GetResolution")]
	private int get_internalHeightmapResolution() { }

	private static int get_internalHeightmapResolution_Injected(IntPtr _unity_self) { }

	[NativeName("GetHeightmap().GetSize")]
	public Vector3 get_size() { }

	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public TreeInstance[] get_treeInstances() { }

	[FreeFunction("TerrainDataScriptingInterface::GetTreePrototypes", HasExplicitThis = True)]
	public TreePrototype[] get_treePrototypes() { }

	private static TreePrototype[] get_treePrototypes_Injected(IntPtr _unity_self) { }

	internal Terrain[] get_users() { }

	private static Terrain[] get_users_Injected(IntPtr _unity_self) { }

	[NativeName("GetSplatDatabase().GetAlphamapResolution")]
	[RequiredByNativeCode]
	internal float GetAlphamapResolutionInternal() { }

	private static float GetAlphamapResolutionInternal_Injected(IntPtr _unity_self) { }

	[StaticAccessor("TerrainDataScriptingInterface", StaticAccessorType::DoubleColon (2))]
	[ThreadSafe]
	private static int GetBoundaryValue(BoundaryValueType type) { }

	public Single[2] GetHeights(int xBase, int yBase, int width, int height) { }

	public Boolean[2] GetHoles(int xBase, int yBase, int width, int height) { }

	[FreeFunction("TerrainDataScriptingInterface::GetHeights", HasExplicitThis = True)]
	private Single[2] Internal_GetHeights(int xBase, int yBase, int width, int height) { }

	private static Single[2] Internal_GetHeights_Injected(IntPtr _unity_self, int xBase, int yBase, int width, int height) { }

	[FreeFunction("TerrainDataScriptingInterface::GetHoles", HasExplicitThis = True)]
	private Boolean[2] Internal_GetHoles(int xBase, int yBase, int width, int height) { }

	private static Boolean[2] Internal_GetHoles_Injected(IntPtr _unity_self, int xBase, int yBase, int width, int height) { }

	[NativeName("GetTreeDatabase().GetInstances")]
	private TreeInstance[] Internal_GetTreeInstances() { }

	private static void Internal_GetTreeInstances_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

}

