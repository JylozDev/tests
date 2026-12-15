namespace UnityEngine.UIElements;

public struct FilterPassContext
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private FilterFunction <filterFunction>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <filterPassIndex>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <readsGamma>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <writesGamma>k__BackingField; //Field offset: 0x75
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <scaledPixelsPerPoint>k__BackingField; //Field offset: 0x78

	public internal FilterFunction filterFunction
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 58
		[CompilerGenerated]
		internal set { } //Length: 65
	}

	internal int filterPassIndex
	{
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal bool readsGamma
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal float scaledPixelsPerPoint
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		internal set { } //Length: 6
	}

	internal bool writesGamma
	{
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public FilterFunction get_filterFunction() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_readsGamma() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_scaledPixelsPerPoint() { }

	[CompilerGenerated]
	internal void set_filterFunction(FilterFunction value) { }

	[CompilerGenerated]
	internal void set_filterPassIndex(int value) { }

	[CompilerGenerated]
	internal void set_readsGamma(bool value) { }

	[CompilerGenerated]
	internal void set_scaledPixelsPerPoint(float value) { }

	[CompilerGenerated]
	internal void set_writesGamma(bool value) { }

}

