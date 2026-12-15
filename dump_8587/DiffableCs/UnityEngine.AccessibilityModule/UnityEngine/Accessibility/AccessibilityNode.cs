namespace UnityEngine.Accessibility;

public class AccessibilityNode
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<AccessibilityNode, Boolean> focusChanged; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Func<Boolean> invoked; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action incremented; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action decremented; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Func<AccessibilityScrollDirection, Boolean> scrolled; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Func<Boolean> dismissed; //Field offset: 0x38
	private AccessibilityHierarchy m_Hierarchy; //Field offset: 0x40
	internal List<AccessibilityNode> childList; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AccessibilityNode <parent>k__BackingField; //Field offset: 0x50
	private string m_Label; //Field offset: 0x58
	private string m_Value; //Field offset: 0x60
	private string m_Hint; //Field offset: 0x68
	private Rect m_Frame; //Field offset: 0x70
	private Func<Rect> m_FrameGetter; //Field offset: 0x80
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <id>k__BackingField; //Field offset: 0x88
	private AccessibilityRole m_Role; //Field offset: 0x8C
	private AccessibilityState m_State; //Field offset: 0x8D
	private bool m_IsActive; //Field offset: 0x8E
	private bool m_AllowsDirectInteraction; //Field offset: 0x8F

	public bool allowsDirectInteraction
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<AccessibilityNode> children
	{
		 get { } //Length: 5
	}

	public Rect frame
	{
		 get { } //Length: 344
		 set { } //Length: 99
	}

	public Func<Rect> frameGetter
	{
		 get { } //Length: 8
	}

	public string hint
	{
		 get { } //Length: 5
	}

	public int id
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public bool isActive
	{
		 get { } //Length: 8
	}

	public string label
	{
		 get { } //Length: 5
	}

	public AccessibilityNode parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessibilityRole role
	{
		 get { } //Length: 8
	}

	public AccessibilityState state
	{
		 get { } //Length: 8
	}

	public string value
	{
		 get { } //Length: 5
	}

	internal void AllocateNative() { }

	private void CreateNativeNodeWithData(ref AccessibilityNodeData nodeData) { }

	internal void FreeNative(bool freeChildren) { }

	public bool get_allowsDirectInteraction() { }

	public IReadOnlyList<AccessibilityNode> get_children() { }

	public Rect get_frame() { }

	public Func<Rect> get_frameGetter() { }

	public string get_hint() { }

	[CompilerGenerated]
	public int get_id() { }

	public bool get_isActive() { }

	public string get_label() { }

	[CompilerGenerated]
	public AccessibilityNode get_parent() { }

	public AccessibilityRole get_role() { }

	public AccessibilityState get_state() { }

	public string get_value() { }

	internal void GetNodeData(ref AccessibilityNodeData nodeData) { }

	internal bool InvokeDecremented() { }

	internal bool InvokeDismissed() { }

	internal void InvokeFocusChanged(bool isNodeFocused) { }

	internal bool InvokeIncremented() { }

	internal bool InvokeNodeInvoked() { }

	internal bool InvokeScrolled(AccessibilityScrollDirection direction) { }

	private bool IsInActiveHierarchy() { }

	internal void NotifyFocusChanged(bool isNodeFocused) { }

	public void set_frame(Rect value) { }

}

