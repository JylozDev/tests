namespace Tripolygon.UModeler.Models;

internal sealed class ValidationAttributeCollection
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PropertyInfo, IEnumerable`1<ValidationAttribute>> <>9__5_0; //Field offset: 0x8
		public static Func<PropertyInfo, ValidationAttribute, <>f__AnonymousType8`2<PropertyInfo, ValidationAttribute>> <>9__5_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType8`2<PropertyInfo, ValidationAttribute>, PropertyInfo> <>9__5_2; //Field offset: 0x18
		public static Func<<>f__AnonymousType8`2<PropertyInfo, ValidationAttribute>, ValidationAttribute> <>9__5_3; //Field offset: 0x20
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, IGrouping`2<PropertyInfo, ValidationAttribute>> <>9__5_4; //Field offset: 0x28
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, PropertyInfo> <>9__5_5; //Field offset: 0x30
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, ValidationAttribute[]> <>9__5_6; //Field offset: 0x38
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, String> <>9__5_7; //Field offset: 0x40
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, ValidationAttribute[]> <>9__5_8; //Field offset: 0x48
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, String> <>9__5_9; //Field offset: 0x50
		public static Func<IGrouping`2<PropertyInfo, ValidationAttribute>, PropertyInfo> <>9__5_10; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<ValidationAttribute> <.ctor>b__5_0(PropertyInfo propertyInfo) { }

		internal <>f__AnonymousType8<PropertyInfo, ValidationAttribute> <.ctor>b__5_1(PropertyInfo propertyInfo, ValidationAttribute attribute) { }

		internal PropertyInfo <.ctor>b__5_10(IGrouping<PropertyInfo, ValidationAttribute> item) { }

		internal PropertyInfo <.ctor>b__5_2(<>f__AnonymousType8<PropertyInfo, ValidationAttribute> <>h__TransparentIdentifier0) { }

		internal ValidationAttribute <.ctor>b__5_3(<>f__AnonymousType8<PropertyInfo, ValidationAttribute> <>h__TransparentIdentifier0) { }

		internal IGrouping<PropertyInfo, ValidationAttribute> <.ctor>b__5_4(IGrouping<PropertyInfo, ValidationAttribute> group) { }

		internal PropertyInfo <.ctor>b__5_5(IGrouping<PropertyInfo, ValidationAttribute> item) { }

		internal ValidationAttribute[] <.ctor>b__5_6(IGrouping<PropertyInfo, ValidationAttribute> item) { }

		internal string <.ctor>b__5_7(IGrouping<PropertyInfo, ValidationAttribute> item) { }

		internal ValidationAttribute[] <.ctor>b__5_8(IGrouping<PropertyInfo, ValidationAttribute> item) { }

		internal string <.ctor>b__5_9(IGrouping<PropertyInfo, ValidationAttribute> item) { }

	}

	private static readonly Dictionary<Type, ValidationAttributeCollection> validationsByType; //Field offset: 0x0
	private readonly Dictionary<PropertyInfo, ValidationAttribute[]> validationsByPropertyInfo; //Field offset: 0x10
	private readonly Dictionary<String, ValidationAttribute[]> validationsByPropertyName; //Field offset: 0x18
	private readonly Dictionary<String, PropertyInfo> propertyInfoByPropertyName; //Field offset: 0x20
	private readonly BindingFlags bindingFlags; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Type <Type>k__BackingField; //Field offset: 0x30

	public Type Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static ValidationAttributeCollection() { }

	public ValidationAttributeCollection(Type type) { }

	public bool CorrectValue(PropertyInstance instance, string propertyName, ref T value) { }

	public static ValidationAttributeCollection Get(Type type) { }

	[CompilerGenerated]
	public Type get_Type() { }

	public void Validate(object instance) { }

	private void Validate(object instance, PropertyInfo propertyInfo) { }

	public static void ValidateByInstance(object instance) { }

}

