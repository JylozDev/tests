namespace Tripolygon.UModelerX.Runtime;

public static class UModelerXCurveMeshEvents
{
	private static readonly HashSet<UModelerXCurveMesh> objs; //Field offset: 0x0
	public static UModelerXCurveMesh ActiveCurrent; //Field offset: 0x8
	[CompilerGenerated]
	private static EventHandler ElementSelectionChanged; //Field offset: 0x10
	[CompilerGenerated]
	private static EventHandler PrefabStatusChanged; //Field offset: 0x18
	[CompilerGenerated]
	private static bool <IsInitialized>k__BackingField; //Field offset: 0x20

	public static event EventHandler ElementSelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event EventHandler PrefabStatusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static UModelerXCurveMesh[] All
	{
		 get { } //Length: 98
	}

	public private static bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static UModelerXCurveMeshEvents() { }

	[CompilerGenerated]
	public static void add_ElementSelectionChanged(EventHandler value) { }

	[CompilerGenerated]
	public static void add_PrefabStatusChanged(EventHandler value) { }

	public static bool Contains(UModelerXCurveMesh item) { }

	internal static void ElementSelectionChange(UModelerXCurveMesh curveMeshMesh) { }

	public static UModelerXCurveMesh[] get_All() { }

	[CompilerGenerated]
	public static bool get_IsInitialized() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Initialize(Func<Boolean> a, IServiceProvider serviceProvider, bool isReloading) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void InvokeDisabledEvent(UModelerXCurveMesh item) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void InvokeEnabledEvent(UModelerXCurveMesh item) { }

	internal static void PrefabStatusChange(UModelerXCurveMesh curveMesh) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Refresh() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Register(UModelerXCurveMesh item) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Release(bool isReloading) { }

	[CompilerGenerated]
	public static void remove_ElementSelectionChanged(EventHandler value) { }

	[CompilerGenerated]
	public static void remove_PrefabStatusChanged(EventHandler value) { }

	[CompilerGenerated]
	private static void set_IsInitialized(bool value) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal static void Unregister(UModelerXCurveMesh item) { }

}

