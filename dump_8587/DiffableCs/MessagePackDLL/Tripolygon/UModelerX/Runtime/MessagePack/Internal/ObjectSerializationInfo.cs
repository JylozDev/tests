namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal class ObjectSerializationInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ConstructorInfo, Boolean> <>9__29_0; //Field offset: 0x8
		public static Func<ConstructorInfo, Boolean> <>9__29_1; //Field offset: 0x10
		public static Func<ConstructorInfo, Boolean> <>9__29_2; //Field offset: 0x18
		public static Func<ConstructorInfo, Int32> <>9__29_3; //Field offset: 0x20
		public static Func<KeyValuePair`2<String, EmittableMember>, String> <>9__29_6; //Field offset: 0x28
		public static Func<KeyValuePair`2<String, EmittableMember>, KeyValuePair`2<String, EmittableMember>> <>9__29_7; //Field offset: 0x30
		public static Func<EmittableMember, Int32> <>9__29_4; //Field offset: 0x38
		public static Func<EmittableMember, Int32> <>9__29_5; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <CreateOrNull>b__29_0(ConstructorInfo x) { }

		internal bool <CreateOrNull>b__29_1(ConstructorInfo x) { }

		internal bool <CreateOrNull>b__29_2(ConstructorInfo x) { }

		internal int <CreateOrNull>b__29_3(ConstructorInfo x) { }

		internal int <CreateOrNull>b__29_4(EmittableMember x) { }

		internal int <CreateOrNull>b__29_5(EmittableMember x) { }

		internal string <CreateOrNull>b__29_6(KeyValuePair<String, EmittableMember> x) { }

		internal KeyValuePair<String, EmittableMember> <CreateOrNull>b__29_7(KeyValuePair<String, EmittableMember> x) { }

	}

	internal class EmittableMember
	{
		[CompilerGenerated]
		private bool <IsWritable>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private bool <IsReadable>k__BackingField; //Field offset: 0x11
		[CompilerGenerated]
		private int <IntKey>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private string <StringKey>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private FieldInfo <FieldInfo>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private PropertyInfo <PropertyInfo>k__BackingField; //Field offset: 0x28

		public FieldInfo FieldInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public int IntKey
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool IsField
		{
			 get { } //Length: 14
		}

		public bool IsProperty
		{
			 get { } //Length: 14
		}

		public bool IsReadable
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool IsValueType
		{
			 get { } //Length: 90
		}

		public bool IsWritable
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string Name
		{
			 get { } //Length: 72
		}

		public PropertyInfo PropertyInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string StringKey
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Type Type
		{
			 get { } //Length: 100
		}

		public EmittableMember() { }

		public void EmitLoadValue(ILGenerator il) { }

		public void EmitStoreValue(ILGenerator il) { }

		[CompilerGenerated]
		public FieldInfo get_FieldInfo() { }

		[CompilerGenerated]
		public int get_IntKey() { }

		public bool get_IsField() { }

		public bool get_IsProperty() { }

		[CompilerGenerated]
		public bool get_IsReadable() { }

		public bool get_IsValueType() { }

		[CompilerGenerated]
		public bool get_IsWritable() { }

		public string get_Name() { }

		[CompilerGenerated]
		public PropertyInfo get_PropertyInfo() { }

		[CompilerGenerated]
		public string get_StringKey() { }

		public Type get_Type() { }

		public DataMemberAttribute GetDataMemberAttribute() { }

		public MessagePackFormatterAttribute GetMessagePackFormatterAttribute() { }

		[CompilerGenerated]
		public void set_FieldInfo(FieldInfo value) { }

		[CompilerGenerated]
		public void set_IntKey(int value) { }

		[CompilerGenerated]
		public void set_IsReadable(bool value) { }

		[CompilerGenerated]
		public void set_IsWritable(bool value) { }

		[CompilerGenerated]
		public void set_PropertyInfo(PropertyInfo value) { }

		[CompilerGenerated]
		public void set_StringKey(string value) { }

	}

	[CompilerGenerated]
	private Type <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsIntKey>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsClass>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private ConstructorInfo <BestmatchConstructor>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private EmittableMember[] <ConstructorParameters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private EmittableMember[] <Members>k__BackingField; //Field offset: 0x30

	public ConstructorInfo BestmatchConstructor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EmittableMember[] ConstructorParameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsClass
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsIntKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsStringKey
	{
		 get { } //Length: 8
	}

	public bool IsStruct
	{
		 get { } //Length: 8
	}

	public EmittableMember[] Members
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private ObjectSerializationInfo() { }

	public static ObjectSerializationInfo CreateOrNull(Type type, bool forceStringKey, bool contractless, bool allowPrivate) { }

	[CompilerGenerated]
	public ConstructorInfo get_BestmatchConstructor() { }

	[CompilerGenerated]
	public EmittableMember[] get_ConstructorParameters() { }

	[CompilerGenerated]
	public bool get_IsClass() { }

	[CompilerGenerated]
	public bool get_IsIntKey() { }

	public bool get_IsStringKey() { }

	public bool get_IsStruct() { }

	[CompilerGenerated]
	public EmittableMember[] get_Members() { }

	[CompilerGenerated]
	public Type get_Type() { }

	[CompilerGenerated]
	public void set_BestmatchConstructor(ConstructorInfo value) { }

	[CompilerGenerated]
	public void set_ConstructorParameters(EmittableMember[] value) { }

	[CompilerGenerated]
	public void set_IsClass(bool value) { }

	[CompilerGenerated]
	public void set_IsIntKey(bool value) { }

	[CompilerGenerated]
	public void set_Members(EmittableMember[] value) { }

	[CompilerGenerated]
	public void set_Type(Type value) { }

	private static bool TryGetNextConstructor(IEnumerator<ConstructorInfo> ctorEnumerator, ref ConstructorInfo ctor) { }

}

