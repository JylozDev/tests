namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
internal static class UIElementsRuntimeUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<BaseRuntimePanel> <>9__60_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__6_0(int displayIndex, int sortOrder) { }

		internal int <SortPanels>b__60_0(BaseRuntimePanel runtimePanelA, BaseRuntimePanel runtimePanelB) { }

	}

	internal sealed class CreateRuntimePanelDelegate : MulticastDelegate
	{

		public CreateRuntimePanelDelegate(object object, IntPtr method) { }

		public override BaseRuntimePanel Invoke(ScriptableObject ownerObject) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<BaseRuntimePanel> onCreatePanel; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<BaseRuntimePanel> onWillDestroyPanel; //Field offset: 0x8
	private static bool s_RegisteredPlayerloopCallback; //Field offset: 0x10
	private static readonly List<BaseRuntimePanel> s_SortedScreenOverlayPanels; //Field offset: 0x18
	private static readonly List<BaseRuntimePanel> s_CachedWorldSpacePanels; //Field offset: 0x20
	private static readonly List<BaseRuntimePanel> s_SortedPlayerPanels; //Field offset: 0x28
	private static bool s_PanelOrderingOrDrawInCameraDirty; //Field offset: 0x30
	internal static int s_ResolvedSortingIndexMax; //Field offset: 0x34
	private static int currentOverlayIndex; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static object <activeEventSystem>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Nullable<Boolean> <overrideUseDefaultEventSystem>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static bool <autoUpdateEventSystem>k__BackingField; //Field offset: 0x4A
	private static DefaultEventSystem s_DefaultEventSystem; //Field offset: 0x50
	private static List<PanelSettings> s_PotentiallyEmptyPanelSettings; //Field offset: 0x58

	public static event Action<BaseRuntimePanel> onCreatePanel
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	internal static object activeEventSystem
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 110
	}

	internal static bool autoUpdateEventSystem
	{
		[CompilerGenerated]
		internal get { } //Length: 79
	}

	internal static DefaultEventSystem defaultEventSystem
	{
		internal get { } //Length: 199
	}

	internal static Nullable<Boolean> overrideUseDefaultEventSystem
	{
		[CompilerGenerated]
		internal get { } //Length: 79
		[CompilerGenerated]
		internal set { } //Length: 85
	}

	internal static bool useDefaultEventSystem
	{
		internal get { } //Length: 306
	}

	private static UIElementsRuntimeUtility() { }

	[CompilerGenerated]
	public static void add_onCreatePanel(Action<BaseRuntimePanel> value) { }

	internal static void BeginRenderOverlays(int displayIndex) { }

	public static EventBase CreateEvent(Event systemEvent) { }

	public static void DisableRenderingAndInputCallbacks() { }

	public static void DisposeRuntimePanel(ScriptableObject ownerObject) { }

	public static void EnableRenderingAndInputCallbacks() { }

	internal static void EndRenderOverlays(int displayIndex) { }

	public static BaseRuntimePanel FindOrCreateRuntimePanel(ScriptableObject ownerObject, CreateRuntimePanelDelegate createDelegate) { }

	private static Vector2 FlipDeltaY(Vector2 delta) { }

	internal static Vector2 FlipY(Vector2 p, float displayHeight) { }

	[CompilerGenerated]
	internal static object get_activeEventSystem() { }

	[CompilerGenerated]
	internal static bool get_autoUpdateEventSystem() { }

	internal static DefaultEventSystem get_defaultEventSystem() { }

	[CompilerGenerated]
	internal static Nullable<Boolean> get_overrideUseDefaultEventSystem() { }

	internal static bool get_useDefaultEventSystem() { }

	private static void GetPlayerPanelsByRenderMode(List<BaseRuntimePanel> outScreenSpaceOverlayPanels, List<BaseRuntimePanel> outWorldSpacePanels) { }

	private static float GetRuntimeDisplayHeight(int targetDisplay) { }

	public static List<BaseRuntimePanel> GetSortedPlayerPanels() { }

	public static List<BaseRuntimePanel> GetSortedScreenOverlayPlayerPanels() { }

	internal static List<BaseRuntimePanel> GetWorldSpacePlayerPanels() { }

	internal static void MarkPotentiallyEmpty(PanelSettings settings) { }

	internal static Vector2 MultiDisplayBottomLeftToPanelPosition(Vector2 position, out Nullable<Int32>& targetDisplay) { }

	internal static Vector2 MultiDisplayToLocalScreenPosition(Vector2 position, out Nullable<Int32>& targetDisplay) { }

	internal static Vector2 PanelToScreenBottomLeftPosition(Vector2 panelPosition, int targetDisplay) { }

	private static void RegisterCachedPanelInternal(int instanceID, IPanel panel) { }

	public static void RegisterEventSystem(object eventSystem) { }

	[CompilerGenerated]
	public static void remove_onCreatePanel(Action<BaseRuntimePanel> value) { }

	private static void RemoveCachedPanelInternal(int instanceID) { }

	internal static void RemoveUnusedPanels() { }

	public static void RenderOffscreenPanels() { }

	internal static void RenderOverlaysBeforePriority(int displayIndex, float maxPriority) { }

	public static void RenderPanel(BaseRuntimePanel panel, bool restoreState = true) { }

	public static void RepaintPanel(BaseRuntimePanel panel) { }

	public static void RepaintPanels(bool onlyOffscreen) { }

	internal static Vector2 ScreenBottomLeftToPanelDelta(Vector2 delta) { }

	internal static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay) { }

	[CompilerGenerated]
	private static void set_activeEventSystem(object value) { }

	[CompilerGenerated]
	internal static void set_overrideUseDefaultEventSystem(Nullable<Boolean> value) { }

	internal static void SetPanelOrderingDirty() { }

	internal static void SetPanelsDrawInCameraDirty() { }

	private static void SortPanels() { }

	public static void UnregisterEventSystem(object eventSystem) { }

	internal static void UpdateEventSystem() { }

	public static void UpdatePanels() { }

}

