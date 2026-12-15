namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
internal struct LayoutConfig
{
	private readonly LayoutDataAccess m_Access; //Field offset: 0x0
	private readonly LayoutHandle m_Handle; //Field offset: 0x38

	public LayoutBaselineFunction Baseline
	{
		 get { } //Length: 111
	}

	public LayoutHandle Handle
	{
		 get { } //Length: 5
	}

	public LayoutMeasureFunction Measure
	{
		 get { } //Length: 111
		 set { } //Length: 15
	}

	public float PointScaleFactor
	{
		 get { } //Length: 12
	}

	public static LayoutConfig Undefined
	{
		 get { } //Length: 48
	}

	internal LayoutConfig(LayoutDataAccess access, LayoutHandle handle) { }

	public LayoutBaselineFunction get_Baseline() { }

	public LayoutHandle get_Handle() { }

	public LayoutMeasureFunction get_Measure() { }

	public float get_PointScaleFactor() { }

	public static LayoutConfig get_Undefined() { }

	public void set_Measure(LayoutMeasureFunction value) { }

}

