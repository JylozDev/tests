namespace Tripolygon.UModeler.Models;

public class UMPropertyDescriptor : PropertyDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, IEnumerable`1<Type>> <>9__72_0; //Field offset: 0x8
		public static Func<Assembly, Type, <>f__AnonymousType3`2<Assembly, Type>> <>9__72_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, Boolean> <>9__72_2; //Field offset: 0x18
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, <>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute>> <>9__72_3; //Field offset: 0x20
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute>, Boolean> <>9__72_4; //Field offset: 0x28
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute>, <>f__AnonymousType9`2<Type, Type>> <>9__72_5; //Field offset: 0x30
		public static Func<Assembly, IEnumerable`1<Type>> <>9__73_0; //Field offset: 0x38
		public static Func<Assembly, Type, <>f__AnonymousType3`2<Assembly, Type>> <>9__73_1; //Field offset: 0x40
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, Boolean> <>9__73_2; //Field offset: 0x48
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, <>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute>> <>9__73_3; //Field offset: 0x50
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute>, Boolean> <>9__73_4; //Field offset: 0x58
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute>, <>f__AnonymousType10`2<Type, Type>> <>9__73_5; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <InitializePropertyDescriptors>b__72_0(Assembly assembly) { }

		internal <>f__AnonymousType3<Assembly, Type> <InitializePropertyDescriptors>b__72_1(Assembly assembly, Type type) { }

		internal bool <InitializePropertyDescriptors>b__72_2(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute> <InitializePropertyDescriptors>b__72_3(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <InitializePropertyDescriptors>b__72_4(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute> <>h__TransparentIdentifier1) { }

		internal <>f__AnonymousType9<Type, Type> <InitializePropertyDescriptors>b__72_5(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyDescriptorAttribute> <>h__TransparentIdentifier1) { }

		internal IEnumerable<Type> <InitializeTypeConverters>b__73_0(Assembly assembly) { }

		internal <>f__AnonymousType3<Assembly, Type> <InitializeTypeConverters>b__73_1(Assembly assembly, Type type) { }

		internal bool <InitializeTypeConverters>b__73_2(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute> <InitializeTypeConverters>b__73_3(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <InitializeTypeConverters>b__73_4(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute> <>h__TransparentIdentifier1) { }

		internal <>f__AnonymousType10<Type, Type> <InitializeTypeConverters>b__73_5(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, UMPropertyTypeConverterAttribute> <>h__TransparentIdentifier1) { }

	}

	[CompilerGenerated]
	private sealed class <GetCustomAttributes>d__75 : IEnumerable<Attribute>, IEnumerable, IEnumerator<Attribute>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Attribute <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private MemberInfo propertyInfo; //Field offset: 0x28
		public MemberInfo <>3__propertyInfo; //Field offset: 0x30
		private Attribute[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private override Attribute System.Collections.Generic.IEnumerator<System.Attribute>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetCustomAttributes>d__75(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Attribute> System.Collections.Generic.IEnumerable<System.Attribute>.GetEnumerator() { }

		[DebuggerHidden]
		private override Attribute System.Collections.Generic.IEnumerator<System.Attribute>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class UMPropertyDescriptorInternal : UMPropertyDescriptor
	{

		public UMPropertyDescriptorInternal(PropertyInfo propertyInfo) { }

	}

	private static readonly Dictionary<Type, Type> descriptoprTypeByType; //Field offset: 0x0
	private static bool isInitialized; //Field offset: 0x8
	private readonly IUMPropertyAttribute attribute; //Field offset: 0x88
	private readonly PropertyInfo propertyInfo; //Field offset: 0x90
	[CompilerGenerated]
	private readonly string <DisplayName>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly string <ContextName>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly string <OtherKey>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly string <Comment>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly string <ShortcutID>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly String[] <Dependencies>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly int <Order>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly string <Category>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly object <DefaultValue>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly Type <ComponentType>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly bool <IsLazy>k__BackingField; //Field offset: 0xF0

	public virtual string Category
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Comment
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual Type ComponentType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ContextName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual TypeConverter Converter
	{
		 get { } //Length: 147
	}

	public override object DefaultValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public String[] Dependencies
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public bool IsStatic
	{
		 get { } //Length: 100
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Order
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public string OtherKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string PropertyName
	{
		 get { } //Length: 45
	}

	public virtual Type PropertyType
	{
		 get { } //Length: 45
	}

	public override Type SerializationType
	{
		 get { } //Length: 45
	}

	public string ShortcutID
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual bool SupportsChangeEvents
	{
		 get { } //Length: 3
	}

	private static UMPropertyDescriptor() { }

	protected UMPropertyDescriptor(PropertyInfo propertyInfo) { }

	public virtual bool CanResetValue(object component) { }

	public override object ConvertFromSerialization(object value) { }

	public override object ConvertToSerialization(object value) { }

	public static UMPropertyDescriptor CreateDescriptor(PropertyInfo propertyInfo) { }

	[CompilerGenerated]
	public virtual string get_Category() { }

	[CompilerGenerated]
	public string get_Comment() { }

	[CompilerGenerated]
	public virtual Type get_ComponentType() { }

	[CompilerGenerated]
	public string get_ContextName() { }

	public virtual TypeConverter get_Converter() { }

	[CompilerGenerated]
	public override object get_DefaultValue() { }

	[CompilerGenerated]
	public String[] get_Dependencies() { }

	[CompilerGenerated]
	public virtual string get_DisplayName() { }

	[CompilerGenerated]
	public override bool get_IsLazy() { }

	public virtual bool get_IsReadOnly() { }

	public bool get_IsStatic() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public int get_Order() { }

	[CompilerGenerated]
	public string get_OtherKey() { }

	public string get_PropertyName() { }

	public virtual Type get_PropertyType() { }

	public override Type get_SerializationType() { }

	[CompilerGenerated]
	public string get_ShortcutID() { }

	public virtual bool get_SupportsChangeEvents() { }

	public virtual PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter) { }

	public static TypeConverter GetConverter(Type type) { }

	[IteratorStateMachine(typeof(<GetCustomAttributes>d__75))]
	private static IEnumerable<Attribute> GetCustomAttributes(MemberInfo propertyInfo) { }

	private object GetDefaultValue() { }

	private static Type GetDescriptorType(Type propertyType) { }

	public virtual int GetHashCode() { }

	public virtual object GetValue(object component) { }

	internal static void Initialize() { }

	private static void InitializePropertyDescriptors() { }

	private static void InitializeTypeConverters() { }

	internal void InvokeValueChanged(object component) { }

	protected override void OnValidate() { }

	public virtual void ResetValue(object component) { }

	public virtual void SetValue(object component, object value) { }

	public virtual bool ShouldSerializeValue(object component) { }

	public virtual string ToString() { }

	internal void Validate() { }

}

