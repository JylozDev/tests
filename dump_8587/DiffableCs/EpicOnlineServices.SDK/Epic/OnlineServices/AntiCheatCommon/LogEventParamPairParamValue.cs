namespace Epic.OnlineServices.AntiCheatCommon;

public struct LogEventParamPairParamValue
{
	private Nullable<IntPtr> m_ClientHandle; //Field offset: 0x0
	private Utf8String m_String; //Field offset: 0x10
	private Nullable<UInt32> m_UInt32; //Field offset: 0x18
	private Nullable<Int32> m_Int32; //Field offset: 0x20
	private Nullable<UInt64> m_UInt64; //Field offset: 0x28
	private Nullable<Int64> m_Int64; //Field offset: 0x38
	private Nullable<Vec3f> m_Vec3f; //Field offset: 0x48
	private Nullable<Quat> m_Quat; //Field offset: 0x58
	private Nullable<Single> m_Float; //Field offset: 0x6C
	private AntiCheatCommonEventParamType m_ParamValueType; //Field offset: 0x74

	public Nullable<IntPtr> ClientHandle
	{
		 get { } //Length: 23
		 set { } //Length: 14
	}

	public Nullable<Single> Float
	{
		 get { } //Length: 14
		 set { } //Length: 12
	}

	public Nullable<Int32> Int32
	{
		 get { } //Length: 14
		 set { } //Length: 12
	}

	public Nullable<Int64> Int64
	{
		 get { } //Length: 24
		 set { } //Length: 15
	}

	public AntiCheatCommonEventParamType ParamValueType
	{
		 get { } //Length: 4
	}

	public Nullable<Quat> Quat
	{
		 get { } //Length: 38
		 set { } //Length: 21
	}

	public Utf8String String
	{
		 get { } //Length: 14
		 set { } //Length: 35
	}

	public Nullable<UInt32> UInt32
	{
		 get { } //Length: 14
		 set { } //Length: 12
	}

	public Nullable<UInt64> UInt64
	{
		 get { } //Length: 24
		 set { } //Length: 15
	}

	public Nullable<Vec3f> Vec3f
	{
		 get { } //Length: 24
		 set { } //Length: 15
	}

	public Nullable<IntPtr> get_ClientHandle() { }

	public Nullable<Single> get_Float() { }

	public Nullable<Int32> get_Int32() { }

	public Nullable<Int64> get_Int64() { }

	public AntiCheatCommonEventParamType get_ParamValueType() { }

	public Nullable<Quat> get_Quat() { }

	public Utf8String get_String() { }

	public Nullable<UInt32> get_UInt32() { }

	public Nullable<UInt64> get_UInt64() { }

	public Nullable<Vec3f> get_Vec3f() { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<Vec3f> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<Int64> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<UInt64> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<Int32> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<UInt32> value) { }

	public static LogEventParamPairParamValue op_Implicit(string value) { }

	public static LogEventParamPairParamValue op_Implicit(Utf8String value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<IntPtr> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<Single> value) { }

	public static LogEventParamPairParamValue op_Implicit(Nullable<Quat> value) { }

	public void set_ClientHandle(Nullable<IntPtr> value) { }

	public void set_Float(Nullable<Single> value) { }

	public void set_Int32(Nullable<Int32> value) { }

	public void set_Int64(Nullable<Int64> value) { }

	public void set_Quat(Nullable<Quat> value) { }

	public void set_String(Utf8String value) { }

	public void set_UInt32(Nullable<UInt32> value) { }

	public void set_UInt64(Nullable<UInt64> value) { }

	public void set_Vec3f(Nullable<Vec3f> value) { }

}

