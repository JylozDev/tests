namespace UnityEngine.UIElements;

public struct StartDragArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly string <title>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private readonly DragVisualMode <visualMode>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Hashtable <genericData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private IReadOnlyList<EntityId> <entityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private String[] <assetPaths>k__BackingField; //Field offset: 0x20

	internal String[] assetPaths
	{
		[CompilerGenerated]
		[IsReadOnly]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal IReadOnlyList<EntityId> entityIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Hashtable genericData
	{
		[CompilerGenerated]
		[IsReadOnly]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal EventModifiers modifiers
	{
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public string title
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public DragVisualMode visualMode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public StartDragArgs(string title, DragVisualMode visualMode) { }

	internal StartDragArgs(string title, DragVisualMode visualMode, EventModifiers modifiers) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal String[] get_assetPaths() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal IReadOnlyList<EntityId> get_entityIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal Hashtable get_genericData() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_title() { }

	[CompilerGenerated]
	[IsReadOnly]
	public DragVisualMode get_visualMode() { }

	[CompilerGenerated]
	private void set_assetPaths(String[] value) { }

	[CompilerGenerated]
	private void set_entityIds(IReadOnlyList<EntityId> value) { }

	[CompilerGenerated]
	private void set_genericData(Hashtable value) { }

	[CompilerGenerated]
	internal void set_modifiers(EventModifiers value) { }

	public void SetGenericData(string key, object data) { }

}

