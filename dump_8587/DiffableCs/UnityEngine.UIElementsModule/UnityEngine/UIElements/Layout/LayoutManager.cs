namespace UnityEngine.UIElements.Layout;

internal class LayoutManager : IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static EventHandler <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Initialize>b__9_0(object _, EventArgs __) { }

	}

	private enum SharedManagerState : int
	{
		Uninitialized = 0,
		Initialized = 1,
		Shutdown = 2,
	}

	private static SharedManagerState s_Initialized; //Field offset: 0x0
	private static bool s_AppDomainUnloadRegistered; //Field offset: 0x4
	private static LayoutManager s_SharedInstance; //Field offset: 0x8
	private static readonly List<LayoutManager> s_Managers; //Field offset: 0x10
	private readonly int m_Index; //Field offset: 0x10
	private LayoutDataStore m_Nodes; //Field offset: 0x18
	private LayoutDataStore m_Configs; //Field offset: 0x30
	private readonly ConcurrentQueue<LayoutHandle> m_NodesToFree; //Field offset: 0x48
	private readonly LayoutHandle m_DefaultConfig; //Field offset: 0x50
	private readonly ManagedObjectStore<LayoutMeasureFunction> m_ManagedMeasureFunctions; //Field offset: 0x58
	private readonly ManagedObjectStore<LayoutBaselineFunction> m_ManagedBaselineFunctions; //Field offset: 0x60
	private readonly ManagedObjectStore<GCHandle> m_ManagedOwners; //Field offset: 0x68
	private readonly ProfilerMarker m_CollectMarker; //Field offset: 0x70
	private int m_HighMark; //Field offset: 0x78

	private static int DefaultCapacity
	{
		private get { } //Length: 6
	}

	public static bool IsSharedManagerCreated
	{
		 get { } //Length: 81
	}

	public static LayoutManager SharedManager
	{
		 get { } //Length: 83
	}

	private static LayoutManager() { }

	public LayoutManager(Allocator allocator, int initialNodeCapacity) { }

	public LayoutManager(Allocator allocator) { }

	public void Collect() { }

	public LayoutConfig CreateConfig() { }

	public LayoutNode CreateNode() { }

	private LayoutNode CreateNodeInternal(LayoutHandle configHandle) { }

	public void DestroyConfig(ref LayoutConfig config) { }

	public override void Dispose() { }

	public void EnqueueNodeForRecycling(ref LayoutNode node) { }

	private void FreeNode(LayoutHandle handle) { }

	private static int get_DefaultCapacity() { }

	public static bool get_IsSharedManagerCreated() { }

	public static LayoutManager get_SharedManager() { }

	private LayoutDataAccess GetAccess() { }

	public LayoutBaselineFunction GetBaselineFunction(LayoutHandle handle) { }

	public LayoutConfig GetDefaultConfig() { }

	internal static LayoutManager GetManager(int index) { }

	public LayoutMeasureFunction GetMeasureFunction(LayoutHandle handle) { }

	public VisualElement GetOwner(LayoutHandle handle) { }

	private static void Initialize() { }

	public void SetMeasureFunction(LayoutHandle handle, LayoutMeasureFunction value) { }

	public void SetOwner(LayoutHandle handle, VisualElement value) { }

	private static void Shutdown() { }

	private void TryRecycleNodes() { }

	private void TryRecycleSingleNode() { }

}

