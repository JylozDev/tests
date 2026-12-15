namespace UnityEngine.Accessibility;

[NativeHeader("Modules/Accessibility/Bindings/AccessibilityNodeData.bindings.h")]
[NativeHeader("Modules/Accessibility/Native/AccessibilityNodeData.h")]
[NativeType(CodegenOptions::Custom (1), "MonoAccessibilityNodeData")]
[RequiredByNativeCode]
internal struct AccessibilityNodeData
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Int32[] <childIds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <label>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <value>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <hint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Rect <frame>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <nodeId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <parentId>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AccessibilityRole <role>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AccessibilityState <state>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <isActive>k__BackingField; //Field offset: 0x3A
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <allowsDirectInteraction>k__BackingField; //Field offset: 0x3B
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <implementsInvoked>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <implementsScrolled>k__BackingField; //Field offset: 0x3D
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <implementsDismissed>k__BackingField; //Field offset: 0x3E

	public bool allowsDirectInteraction
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Int32[] childIds
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Rect frame
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string hint
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool implementsDismissed
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool implementsInvoked
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool implementsScrolled
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool isActive
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string label
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int nodeId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int parentId
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AccessibilityRole role
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AccessibilityState state
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string value
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AccessibilityNodeData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_nodeId() { }

	[CompilerGenerated]
	public void set_allowsDirectInteraction(bool value) { }

	[CompilerGenerated]
	public void set_childIds(Int32[] value) { }

	[CompilerGenerated]
	public void set_frame(Rect value) { }

	[CompilerGenerated]
	public void set_hint(string value) { }

	[CompilerGenerated]
	public void set_implementsDismissed(bool value) { }

	[CompilerGenerated]
	public void set_implementsInvoked(bool value) { }

	[CompilerGenerated]
	public void set_implementsScrolled(bool value) { }

	[CompilerGenerated]
	public void set_isActive(bool value) { }

	[CompilerGenerated]
	public void set_label(string value) { }

	[CompilerGenerated]
	public void set_nodeId(int value) { }

	[CompilerGenerated]
	public void set_parentId(int value) { }

	[CompilerGenerated]
	public void set_role(AccessibilityRole value) { }

	[CompilerGenerated]
	public void set_state(AccessibilityState value) { }

	[CompilerGenerated]
	public void set_value(string value) { }

}

