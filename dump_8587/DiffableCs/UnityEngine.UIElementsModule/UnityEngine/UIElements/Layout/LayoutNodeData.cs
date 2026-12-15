namespace UnityEngine.UIElements.Layout;

internal struct LayoutNodeData
{
	[Flags]
	public enum FlexStatus : int
	{
		IsDirty = 1,
		HasNewLayout = 4,
		DependsOnParentSize = 64,
		UsesMeasure = 128,
		UsesBaseline = 256,
		Fixed = 8,
		MinViolation = 16,
		MaxViolation = 32,
	}

	public FixedBuffer2<LayoutValue> ResolvedDimensions; //Field offset: 0x0
	private float TargetSize; //Field offset: 0x10
	public int ManagedOwnerIndex; //Field offset: 0x14
	public int LineIndex; //Field offset: 0x18
	public LayoutHandle Config; //Field offset: 0x1C
	public LayoutHandle Parent; //Field offset: 0x24
	public LayoutHandle NextChild; //Field offset: 0x2C
	public LayoutList<LayoutHandle> Children; //Field offset: 0x38
	private FlexStatus Status; //Field offset: 0x40

	public bool HasNewLayout
	{
		 get { } //Length: 9
		 set { } //Length: 25
	}

	public bool IsDirty
	{
		 get { } //Length: 7
		 set { } //Length: 25
	}

	public bool UsesBaseline
	{
		 set { } //Length: 27
	}

	public bool UsesMeasure
	{
		 get { } //Length: 9
		 set { } //Length: 27
	}

	public bool get_HasNewLayout() { }

	public bool get_IsDirty() { }

	public bool get_UsesMeasure() { }

	public void set_HasNewLayout(bool value) { }

	public void set_IsDirty(bool value) { }

	public void set_UsesBaseline(bool value) { }

	public void set_UsesMeasure(bool value) { }

}

