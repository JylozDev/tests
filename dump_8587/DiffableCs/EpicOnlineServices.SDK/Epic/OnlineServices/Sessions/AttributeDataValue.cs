namespace Epic.OnlineServices.Sessions;

public struct AttributeDataValue
{
	private Nullable<Int64> m_AsInt64; //Field offset: 0x0
	private Nullable<Double> m_AsDouble; //Field offset: 0x10
	private Nullable<Boolean> m_AsBool; //Field offset: 0x20
	private Utf8String m_AsUtf8; //Field offset: 0x28
	private AttributeType m_ValueType; //Field offset: 0x30

	public Nullable<Boolean> AsBool
	{
		 get { } //Length: 14
		 set { } //Length: 12
	}

	public Nullable<Double> AsDouble
	{
		 get { } //Length: 24
		 set { } //Length: 15
	}

	public Nullable<Int64> AsInt64
	{
		 get { } //Length: 23
		 set { } //Length: 14
	}

	public Utf8String AsUtf8
	{
		 get { } //Length: 14
		 set { } //Length: 35
	}

	public AttributeType ValueType
	{
		 get { } //Length: 4
	}

	public Nullable<Boolean> get_AsBool() { }

	public Nullable<Double> get_AsDouble() { }

	public Nullable<Int64> get_AsInt64() { }

	public Utf8String get_AsUtf8() { }

	public AttributeType get_ValueType() { }

	public static AttributeDataValue op_Implicit(Nullable<Int64> value) { }

	public static AttributeDataValue op_Implicit(Nullable<Double> value) { }

	public static AttributeDataValue op_Implicit(Nullable<Boolean> value) { }

	public static AttributeDataValue op_Implicit(Utf8String value) { }

	public static AttributeDataValue op_Implicit(string value) { }

	public void set_AsBool(Nullable<Boolean> value) { }

	public void set_AsDouble(Nullable<Double> value) { }

	public void set_AsInt64(Nullable<Int64> value) { }

	public void set_AsUtf8(Utf8String value) { }

}

