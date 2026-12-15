namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule", "UnityEditor.VectorGraphicsModule"})]
internal abstract class BaseVisualElementPanel : IPanel, IDisposable, IGroupBox
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AbstractGenericMenu> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal AbstractGenericMenu <.ctor>b__28_0() { }

	}

	internal static readonly Vector2 s_OutsidePanelCoordinates; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<BaseVisualElementPanel> panelDisposed; //Field offset: 0x10
	private UIElementsBridge m_UIElementsBridge; //Field offset: 0x18
	private float m_Scale; //Field offset: 0x20
	internal LayoutConfig layoutConfig; //Field offset: 0x28
	private float m_PixelsPerPoint; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <referenceSpritePixelsPerUnit>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PanelClearSettings <clearSettings>k__BackingField; //Field offset: 0x70
	internal IPanelRenderer panelRenderer; //Field offset: 0x88
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <duringLayoutPhase>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private RepaintData <repaintData>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ICursorManager <cursorManager>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ContextualMenuManager <contextualMenuManager>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private DataBindingManager <dataBindingManager>k__BackingField; //Field offset: 0xB0
	private TimerEventScheduler m_Scheduler; //Field offset: 0xB8
	private TimeFunction m_TimeSinceStartupFunc; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <disposed>k__BackingField; //Field offset: 0xC8
	internal ElementUnderPointer m_TopElementUnderPointers; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action isFlatChanged; //Field offset: 0xD8
	private bool m_IsFlat; //Field offset: 0xE0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action atlasChanged; //Field offset: 0xE8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private HierarchyEvent hierarchyChanged; //Field offset: 0xF0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<IPanel> beforeUpdate; //Field offset: 0xF8
	public readonly Lazy<HashSet`1<TextElement>> textElementRegistry; //Field offset: 0x100
	internal Func<AbstractGenericMenu> CreateMenuFunctor; //Field offset: 0x108

	internal event Action atlasChanged
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event HierarchyEvent hierarchyChanged
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action isFlatChanged
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action<BaseVisualElementPanel> panelDisposed
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public abstract AtlasBase atlas
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal PanelClearSettings clearSettings
	{
		[CompilerGenerated]
		internal get { } //Length: 20
		[CompilerGenerated]
		internal set { } //Length: 17
	}

	public abstract ContextType contextType
	{
		 get { } //Length: 0
	}

	public internal override ContextualMenuManager contextualMenuManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal override ICursorManager cursorManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal override DataBindingManager dataBindingManager
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	public abstract EventDispatcher dispatcher
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal bool disposed
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool duringLayoutPhase
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public abstract FocusController focusController
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract GetViewDataDictionary getViewDataDictionary
	{
		 get { } //Length: 0
	}

	internal abstract uint hierarchyVersion
	{
		internal get { } //Length: 0
	}

	public abstract int IMGUIContainersCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public abstract EventInterests IMGUIEventInterests
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public override bool isDirty
	{
		 get { } //Length: 73
	}

	public bool isFlat
	{
		 get { } //Length: 8
		 set { } //Length: 68
	}

	public abstract ScriptableObject ownerObject
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float referenceSpritePixelsPerUnit
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	internal override RepaintData repaintData
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 19
	}

	internal abstract uint repaintVersion
	{
		internal get { } //Length: 0
	}

	public abstract IMGUIContainer rootIMGUIContainer
	{
		 get { } //Length: 0
	}

	public abstract SavePersistentViewData saveViewData
	{
		 get { } //Length: 0
	}

	internal float scale
	{
		internal get { } //Length: 8
		internal set { } //Length: 166
	}

	public override float scaledPixelsPerPoint
	{
		 get { } //Length: 13
	}

	internal TimerEventScheduler scheduler
	{
		internal get { } //Length: 358
	}

	internal abstract IStylePropertyAnimationSystem styleAnimationSystem
	{
		internal get { } //Length: 0
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 0
	}

	internal TimeFunction TimeSinceStartupFunc
	{
		internal get { } //Length: 8
	}

	internal UIElementsBridge uiElementsBridge
	{
		internal get { } //Length: 102
	}

	internal abstract uint version
	{
		internal get { } //Length: 0
	}

	public abstract VisualElement visualTree
	{
		 get { } //Length: 0
	}

	private static BaseVisualElementPanel() { }

	protected BaseVisualElementPanel() { }

	[CompilerGenerated]
	internal void add_atlasChanged(Action value) { }

	[CompilerGenerated]
	internal void add_hierarchyChanged(HierarchyEvent value) { }

	[CompilerGenerated]
	internal void add_isFlatChanged(Action value) { }

	[CompilerGenerated]
	internal void add_panelDisposed(Action<BaseVisualElementPanel> value) { }

	public abstract void ApplyStyles() { }

	internal void ClearCachedElementUnderPointer(int pointerId, EventBase triggerEvent) { }

	internal bool CommitElementUnderPointers() { }

	internal AbstractGenericMenu CreateMenu() { }

	internal static double DefaultTimeSinceStartup() { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public abstract AtlasBase get_atlas() { }

	[CompilerGenerated]
	internal PanelClearSettings get_clearSettings() { }

	public abstract ContextType get_contextType() { }

	[CompilerGenerated]
	public override ContextualMenuManager get_contextualMenuManager() { }

	[CompilerGenerated]
	internal override ICursorManager get_cursorManager() { }

	[CompilerGenerated]
	internal override DataBindingManager get_dataBindingManager() { }

	public abstract EventDispatcher get_dispatcher() { }

	[CompilerGenerated]
	internal bool get_disposed() { }

	[CompilerGenerated]
	internal bool get_duringLayoutPhase() { }

	public abstract FocusController get_focusController() { }

	public abstract GetViewDataDictionary get_getViewDataDictionary() { }

	internal abstract uint get_hierarchyVersion() { }

	public abstract int get_IMGUIContainersCount() { }

	public abstract EventInterests get_IMGUIEventInterests() { }

	public override bool get_isDirty() { }

	public bool get_isFlat() { }

	public abstract ScriptableObject get_ownerObject() { }

	[CompilerGenerated]
	public float get_referenceSpritePixelsPerUnit() { }

	[CompilerGenerated]
	internal override RepaintData get_repaintData() { }

	internal abstract uint get_repaintVersion() { }

	public abstract IMGUIContainer get_rootIMGUIContainer() { }

	public abstract SavePersistentViewData get_saveViewData() { }

	internal float get_scale() { }

	public override float get_scaledPixelsPerPoint() { }

	internal TimerEventScheduler get_scheduler() { }

	internal abstract IStylePropertyAnimationSystem get_styleAnimationSystem() { }

	internal TimeFunction get_TimeSinceStartupFunc() { }

	internal UIElementsBridge get_uiElementsBridge() { }

	internal abstract uint get_version() { }

	public abstract VisualElement get_visualTree() { }

	internal VisualElement GetTopElementUnderPointer(int pointerId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	protected void InvokeAtlasChanged() { }

	internal void InvokeBeforeUpdate() { }

	internal void InvokeHierarchyChanged(VisualElement ve, HierarchyChangeType changeType, IReadOnlyList<VisualElement> additionalContext = null) { }

	internal abstract void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag) { }

	public override VisualElement Pick(Vector2 point) { }

	public abstract VisualElement Pick(Vector2 point, int pointerId) { }

	public abstract VisualElement PickAll(Vector2 point, List<VisualElement> picked) { }

	internal VisualElement RecomputeTopElementUnderPointer(int pointerId, Vector2 pointerPos, EventBase triggerEvent) { }

	[CompilerGenerated]
	internal void remove_atlasChanged(Action value) { }

	[CompilerGenerated]
	internal void remove_hierarchyChanged(HierarchyEvent value) { }

	[CompilerGenerated]
	internal void remove_isFlatChanged(Action value) { }

	[CompilerGenerated]
	internal void remove_panelDisposed(Action<BaseVisualElementPanel> value) { }

	internal void RemoveElementFromPointerCache(VisualElement e) { }

	public override void Render() { }

	public abstract void Repaint(Event e) { }

	internal void SendEvent(EventBase e, DispatchMode dispatchMode = 1) { }

	public abstract void set_atlas(AtlasBase value) { }

	[CompilerGenerated]
	internal void set_clearSettings(PanelClearSettings value) { }

	[CompilerGenerated]
	internal void set_contextualMenuManager(ContextualMenuManager value) { }

	[CompilerGenerated]
	internal override void set_cursorManager(ICursorManager value) { }

	[CompilerGenerated]
	internal override void set_dataBindingManager(DataBindingManager value) { }

	public abstract void set_dispatcher(EventDispatcher value) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	internal void set_duringLayoutPhase(bool value) { }

	public abstract void set_focusController(FocusController value) { }

	public abstract void set_IMGUIContainersCount(int value) { }

	public abstract void set_IMGUIEventInterests(EventInterests value) { }

	public void set_isFlat(bool value) { }

	protected abstract void set_ownerObject(ScriptableObject value) { }

	[CompilerGenerated]
	public void set_referenceSpritePixelsPerUnit(float value) { }

	[CompilerGenerated]
	internal override void set_repaintData(RepaintData value) { }

	internal void set_scale(float value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal abstract void set_styleAnimationSystem(IStylePropertyAnimationSystem value) { }

	internal void SetSpecializedHierarchyFlagsUpdater() { }

	internal void SetTopElementUnderPointer(int pointerId, VisualElement element, EventBase triggerEvent) { }

	internal void SetTopElementUnderPointer(int pointerId, VisualElement element, Vector2 position) { }

	internal abstract void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	public abstract void TickSchedulingUpdaters() { }

	public long TimeSinceStartupMs() { }

	public double TimeSinceStartupSeconds() { }

	private override void UnityEngine.UIElements.IGroupBox.OnOptionAdded(IGroupBoxOption option) { }

	private override void UnityEngine.UIElements.IGroupBox.OnOptionRemoved(IGroupBoxOption option) { }

	public abstract void UpdateAnimations() { }

	public abstract void UpdateBindings() { }

	public abstract void UpdateDataBinding() { }

	internal bool UpdateElementUnderPointers() { }

	public abstract void UpdateForRepaint() { }

	public abstract void ValidateLayout() { }

}

