namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphDebugSession : IDisposable
{
	internal class DebugDataContainer
	{
		private readonly Dictionary<String, Dictionary`2<EntityId, DebugData>> m_Container; //Field offset: 0x10

		public DebugDataContainer() { }

		public bool AddExecution(string graphName, EntityId executionId, string executionName) { }

		public bool AddGraph(string graphName) { }

		public void Clear() { }

		public void DeleteExecutionIds(string renderGraph, List<EntityId> executionIds) { }

		public DebugData GetDebugData(string renderGraph, EntityId executionId) { }

		public List<DebugExecutionItem> GetExecutions(string graphName) { }

		public List<String> GetRenderGraphs() { }

		public void Invalidate() { }

		public bool RemoveGraph(string graphName) { }

		public void SetDebugData(string renderGraph, EntityId executionId, DebugData data) { }

	}

	[CompilerGenerated]
	private static Action onRegisteredGraphsChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String, EntityId> onDebugDataUpdated; //Field offset: 0x8
	private static RenderGraphDebugSession s_CurrentDebugSession; //Field offset: 0x10
	public static List<String> s_EmptyRegisteredGraphs; //Field offset: 0x18
	public static List<DebugExecutionItem> s_EmptyExecutions; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DebugDataContainer <debugDataContainer>k__BackingField; //Field offset: 0x10

	public static event Action<String, EntityId> onDebugDataUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action onRegisteredGraphsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	public static RenderGraphDebugSession currentDebugSession
	{
		 get { } //Length: 79
	}

	private DebugDataContainer debugDataContainer
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public static bool hasActiveDebugSession
	{
		 get { } //Length: 110
	}

	public abstract bool isActive
	{
		 get { } //Length: 0
	}

	private static RenderGraphDebugSession() { }

	protected RenderGraphDebugSession() { }

	[CompilerGenerated]
	public static void add_onDebugDataUpdated(Action<String, EntityId> value) { }

	[CompilerGenerated]
	public static void add_onRegisteredGraphsChanged(Action value) { }

	public static void Create() { }

	public static void DeleteExecutionIds(string renderGraph, List<EntityId> executionIds) { }

	public override void Dispose() { }

	public static void EndSession() { }

	public static RenderGraphDebugSession get_currentDebugSession() { }

	[CompilerGenerated]
	private DebugDataContainer get_debugDataContainer() { }

	public static bool get_hasActiveDebugSession() { }

	public abstract bool get_isActive() { }

	public static DebugData GetDebugData(string renderGraph, EntityId executionId) { }

	public static List<DebugExecutionItem> GetExecutions(string graphName) { }

	public static List<String> GetRegisteredGraphs() { }

	protected void InvalidateData() { }

	protected void RegisterAllLocallyKnownGraphsAndExecutions() { }

	protected void RegisterExecution(string graphName, EntityId executionId, string executionName) { }

	protected void RegisterGraph(string graphName) { }

	[CompilerGenerated]
	public static void remove_onDebugDataUpdated(Action<String, EntityId> value) { }

	[CompilerGenerated]
	public static void remove_onRegisteredGraphsChanged(Action value) { }

	public static void SetDebugData(string renderGraph, EntityId executionId, DebugData data) { }

	protected void UnregisterGraph(string graphName) { }

}

