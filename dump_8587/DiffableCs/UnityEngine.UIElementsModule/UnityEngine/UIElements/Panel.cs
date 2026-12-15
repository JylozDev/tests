namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class Panel : BaseVisualElementPanel
{
	internal const int k_DefaultPixelsPerUnit = 100; //Field offset: 0x0
	private static ProfilerMarker s_MarkerPickAll; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static LoadResourceFunction <loadResourceFunc>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static TimeMsFunction <TimeSinceStartup>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Panel> beforeAnyRepaint; //Field offset: 0x18
	private VisualElement m_RootContainer; //Field offset: 0x110
	private VisualTreeUpdater m_VisualTreeUpdater; //Field offset: 0x118
	private IStylePropertyAnimationSystem m_StylePropertyAnimationSystem; //Field offset: 0x120
	private string m_PanelName; //Field offset: 0x128
	private uint m_Version; //Field offset: 0x130
	private uint m_RepaintVersion; //Field offset: 0x134
	private uint m_HierarchyVersion; //Field offset: 0x138
	private uint m_LastTickedHierarchyVersion; //Field offset: 0x13C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <isRepainting>k__BackingField; //Field offset: 0x140
	private ProfilerMarker m_MarkerPrepareRepaint; //Field offset: 0x148
	private ProfilerMarker m_MarkerRender; //Field offset: 0x150
	private ProfilerMarker m_MarkerValidateLayout; //Field offset: 0x158
	private ProfilerMarker m_MarkerTickScheduledActions; //Field offset: 0x160
	protected ProfilerMarker m_MarkerTickScheduledActionsPreLayout; //Field offset: 0x168
	protected ProfilerMarker m_MarkerTickScheduledActionsPostLayout; //Field offset: 0x170
	private ProfilerMarker m_MarkerPanelChangeReceiver; //Field offset: 0x178
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventDispatcher <dispatcher>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ScriptableObject <ownerObject>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly ContextType <contextType>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private SavePersistentViewData <saveViewData>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private GetViewDataDictionary <getViewDataDictionary>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private FocusController <focusController>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventInterests <IMGUIEventInterests>k__BackingField; //Field offset: 0x1B0
	private bool m_JustReceivedFocus; //Field offset: 0x1B3
	private IDebugPanelChangeReceiver m_PanelChangeReceiver; //Field offset: 0x1B8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <IMGUIContainersCount>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IMGUIContainer <rootIMGUIContainer>k__BackingField; //Field offset: 0x1C8
	private AtlasBase m_Atlas; //Field offset: 0x1D0
	private bool m_ValidatingLayout; //Field offset: 0x1D8

	public virtual AtlasBase atlas
	{
		 get { } //Length: 10
		 set { } //Length: 130
	}

	public virtual ContextType contextType
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public virtual EventDispatcher dispatcher
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual FocusController focusController
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public virtual GetViewDataDictionary getViewDataDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal virtual uint hierarchyVersion
	{
		internal get { } //Length: 7
	}

	public virtual int IMGUIContainersCount
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual EventInterests IMGUIEventInterests
	{
		[CompilerGenerated]
		 get { } //Length: 24
		[CompilerGenerated]
		 set { } //Length: 21
	}

	private bool isRepainting
	{
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private static LoadResourceFunction loadResourceFunc
	{
		[CompilerGenerated]
		private get { } //Length: 79
	}

	internal string name
	{
		internal get { } //Length: 10
		internal set { } //Length: 43
	}

	public virtual ScriptableObject ownerObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public IDebugPanelChangeReceiver panelChangeReceiver
	{
		 get { } //Length: 8
		 set { } //Length: 169
	}

	internal virtual uint repaintVersion
	{
		internal get { } //Length: 7
	}

	public virtual IMGUIContainer rootIMGUIContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual SavePersistentViewData saveViewData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal virtual IStylePropertyAnimationSystem styleAnimationSystem
	{
		internal get { } //Length: 8
		internal set { } //Length: 218
	}

	[Obsolete("Use the non-static TimeSinceStartupFunc instead")]
	internal static TimeMsFunction TimeSinceStartup
	{
		[CompilerGenerated]
		internal get { } //Length: 79
	}

	internal virtual uint version
	{
		internal get { } //Length: 7
	}

	public virtual VisualElement visualTree
	{
		 get { } //Length: 10
	}

	private static Panel() { }

	public Panel(ScriptableObject ownerObject, ContextType contextType, EventDispatcher dispatcher) { }

	[CompilerGenerated]
	internal static Vector2Int <Pick>g__PixelOf|102_0(Vector2 p) { }

	public virtual void ApplyStyles() { }

	internal void Blur() { }

	private void CreateMarkers() { }

	protected virtual void Dispose(bool disposing) { }

	internal void Focus() { }

	public virtual AtlasBase get_atlas() { }

	[CompilerGenerated]
	public virtual ContextType get_contextType() { }

	[CompilerGenerated]
	public virtual EventDispatcher get_dispatcher() { }

	[CompilerGenerated]
	public virtual FocusController get_focusController() { }

	[CompilerGenerated]
	public virtual GetViewDataDictionary get_getViewDataDictionary() { }

	internal virtual uint get_hierarchyVersion() { }

	[CompilerGenerated]
	public virtual int get_IMGUIContainersCount() { }

	[CompilerGenerated]
	public virtual EventInterests get_IMGUIEventInterests() { }

	[CompilerGenerated]
	private static LoadResourceFunction get_loadResourceFunc() { }

	internal string get_name() { }

	[CompilerGenerated]
	public virtual ScriptableObject get_ownerObject() { }

	public IDebugPanelChangeReceiver get_panelChangeReceiver() { }

	internal virtual uint get_repaintVersion() { }

	[CompilerGenerated]
	public virtual IMGUIContainer get_rootIMGUIContainer() { }

	[CompilerGenerated]
	public virtual SavePersistentViewData get_saveViewData() { }

	internal virtual IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	[CompilerGenerated]
	internal static TimeMsFunction get_TimeSinceStartup() { }

	internal virtual uint get_version() { }

	public virtual VisualElement get_visualTree() { }

	internal virtual IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static object LoadResource(string pathName, Type type, float dpiScaling) { }

	internal virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	private static VisualElement PerformPick(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false) { }

	public virtual VisualElement Pick(Vector2 point, int pointerId) { }

	internal static VisualElement PickAll(VisualElement root, Vector2 point, List<VisualElement> picked = null, bool includeIgnoredElement = false) { }

	public virtual VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	public virtual void Render() { }

	public virtual void Repaint(Event e) { }

	public virtual void set_atlas(AtlasBase value) { }

	[CompilerGenerated]
	public virtual void set_dispatcher(EventDispatcher value) { }

	[CompilerGenerated]
	public virtual void set_focusController(FocusController value) { }

	[CompilerGenerated]
	public virtual void set_IMGUIContainersCount(int value) { }

	[CompilerGenerated]
	public virtual void set_IMGUIEventInterests(EventInterests value) { }

	[CompilerGenerated]
	private void set_isRepainting(bool value) { }

	internal void set_name(string value) { }

	[CompilerGenerated]
	protected virtual void set_ownerObject(ScriptableObject value) { }

	public void set_panelChangeReceiver(IDebugPanelChangeReceiver value) { }

	internal virtual void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	internal virtual void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	public virtual void TickSchedulingUpdaters() { }

	public virtual void UpdateAnimations() { }

	public virtual void UpdateBindings() { }

	public virtual void UpdateDataBinding() { }

	public virtual void UpdateForRepaint() { }

	public void ValidateFocus() { }

	public virtual void ValidateLayout() { }

}

