namespace UnityEngine.UIElements;

public struct FilterParameter : IEquatable<FilterParameter>
{
	[SerializeField]
	private FilterParameterType m_Type; //Field offset: 0x0
	[SerializeField]
	private float m_FloatValue; //Field offset: 0x4
	[SerializeField]
	private Color m_ColorValue; //Field offset: 0x8

	public Color colorValue
	{
		 get { } //Length: 11
		 set { } //Length: 8
	}

	public float floatValue
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public FilterParameterType type
	{
		 get { } //Length: 3
		 set { } //Length: 3
	}

	public virtual bool Equals(object obj) { }

	public override bool Equals(FilterParameter other) { }

	public Color get_colorValue() { }

	public float get_floatValue() { }

	public FilterParameterType get_type() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(FilterParameter a, FilterParameter b) { }

	public static bool op_Inequality(FilterParameter a, FilterParameter b) { }

	public void set_colorValue(Color value) { }

	public void set_floatValue(float value) { }

	public void set_type(FilterParameterType value) { }

	public virtual string ToString() { }

}

