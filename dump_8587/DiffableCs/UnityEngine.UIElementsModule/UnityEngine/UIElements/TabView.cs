namespace UnityEngine.UIElements;

[UxmlElement(null, new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(Tab)})]
public class TabView : VisualElement
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public string key; //Field offset: 0x10

		public <>c__DisplayClass82_0() { }

		internal bool <FindTabByKey>b__0(Tab tab) { }

	}

	private class TabViewContentContainer : VisualElement
	{

		public TabViewContentContainer() { }

		internal virtual void OnChildAdded(VisualElement ve) { }

		internal virtual void OnChildRemoved(VisualElement ve) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlFactory : UxmlFactory<TabView, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlTraits : UxmlTraits
	{
		private readonly UxmlBoolAttributeDescription m_Reorderable; //Field offset: 0x88

		public UxmlTraits() { }

		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	private class ViewState : ISerializationCallbackReceiver
	{
		private bool m_HasPersistedData; //Field offset: 0x10
		[SerializeField]
		private List<String> m_TabOrder; //Field offset: 0x18
		[SerializeField]
		private string m_ActiveTabKey; //Field offset: 0x20

		public ViewState() { }

		internal void Apply(TabView tabView) { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		internal void Save(TabView tabView) { }

	}

	internal static readonly BindingId reorderableProperty; //Field offset: 0x0
	public static readonly string ussClassName; //Field offset: 0x98
	public static readonly string headerContainerClassName; //Field offset: 0xA0
	public static readonly string contentContainerUssClassName; //Field offset: 0xA8
	public static readonly string reorderableUssClassName; //Field offset: 0xB0
	public static readonly string verticalUssClassName; //Field offset: 0xB8
	public static readonly string viewportUssClassName; //Field offset: 0xC0
	public static readonly string nextButtonUssClassName; //Field offset: 0xC8
	public static readonly string previousButtonUssClassName; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly VisualElement <contentViewport>k__BackingField; //Field offset: 0x2C8
	private VisualElement m_HeaderContainer; //Field offset: 0x2D0
	private VisualElement m_ContentContainer; //Field offset: 0x2D8
	private List<Tab> m_Tabs; //Field offset: 0x2E0
	private List<VisualElement> m_TabHeaders; //Field offset: 0x2E8
	private Tab m_ActiveTab; //Field offset: 0x2F0
	private ViewState m_ViewState; //Field offset: 0x2F8
	private bool m_ApplyingViewState; //Field offset: 0x300
	private bool m_Reordering; //Field offset: 0x301
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private RepeatButton <nextButton>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private RepeatButton <previousButton>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Tab, Tab> activeTabChanged; //Field offset: 0x318
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Int32, Int32> tabReordered; //Field offset: 0x320
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<Tab, Int32> tabClosed; //Field offset: 0x328
	private bool m_Reorderable; //Field offset: 0x330

	public Tab activeTab
	{
		 get { } //Length: 8
		 set { } //Length: 463
	}

	public virtual VisualElement contentContainer
	{
		 get { } //Length: 8
	}

	public VisualElement contentViewport
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal VisualElement header
	{
		internal get { } //Length: 8
	}

	internal bool needsButtons
	{
		internal get { } //Length: 26
	}

	internal RepeatButton nextButton
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal RepeatButton previousButton
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[CreateProperty]
	public bool reorderable
	{
		 get { } //Length: 8
		 set { } //Length: 580
	}

	internal float scrollableWidth
	{
		internal get { } //Length: 148
	}

	internal List<VisualElement> tabHeaders
	{
		internal get { } //Length: 8
	}

	internal List<Tab> tabs
	{
		internal get { } //Length: 8
	}

	private static TabView() { }

	public TabView() { }

	[CompilerGenerated]
	private bool <OnNextClicked>b__70_0(VisualElement tab) { }

	[CompilerGenerated]
	private bool <OnPreviousClicked>b__71_0(VisualElement tab) { }

	internal Tab FindTabByKey(string key) { }

	public Tab get_activeTab() { }

	public virtual VisualElement get_contentContainer() { }

	[CompilerGenerated]
	public VisualElement get_contentViewport() { }

	internal VisualElement get_header() { }

	internal bool get_needsButtons() { }

	[CompilerGenerated]
	internal RepeatButton get_nextButton() { }

	[CompilerGenerated]
	internal RepeatButton get_previousButton() { }

	public bool get_reorderable() { }

	internal float get_scrollableWidth() { }

	internal List<VisualElement> get_tabHeaders() { }

	internal List<Tab> get_tabs() { }

	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	private void OnElementAdded(VisualElement ve) { }

	private void OnElementRemoved(VisualElement ve) { }

	private void OnGeometryChanged(GeometryChangedEvent evt) { }

	private void OnNextClicked() { }

	private void OnPreviousClicked() { }

	private void OnTabClosed(Tab tab) { }

	private void OnTabSelected(Tab tab) { }

	internal virtual void OnViewDataReady() { }

	public void ReorderTab(int from, int to) { }

	private void SaveViewState() { }

	public void set_activeTab(Tab value) { }

	[CompilerGenerated]
	private void set_nextButton(RepeatButton value) { }

	[CompilerGenerated]
	private void set_previousButton(RepeatButton value) { }

	public void set_reorderable(bool value) { }

	internal void UpdateButtons(Vector3 contentTransform) { }

	private void UpdateIndexes() { }

}

