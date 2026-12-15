namespace Tripolygon.UModeler.Models;

public class UMPropertyContextGroup : INotifyPropertyChanged, IDisposable, ICustomTypeDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UMPropertyContext, IEnumerable`1<UMPropertyDescriptor>> <>9__5_0; //Field offset: 0x8
		public static Func<UMPropertyContext, UMPropertyDescriptor, <>f__AnonymousType6`2<UMPropertyDescriptor, UMPropertyContext>> <>9__5_1; //Field offset: 0x10
		public static Func<UMPropertyContext, IEnumerable`1<UMPropertyDescriptor>> <>9__5_2; //Field offset: 0x18
		public static Func<UMPropertyContext, UMPropertyDescriptor, <>f__AnonymousType7`2<UMPropertyContext, UMPropertyDescriptor>> <>9__5_3; //Field offset: 0x20
		public static Func<<>f__AnonymousType7`2<UMPropertyContext, UMPropertyDescriptor>, String> <>9__5_4; //Field offset: 0x28
		public static Func<<>f__AnonymousType7`2<UMPropertyContext, UMPropertyDescriptor>, UMPropertyDescriptor> <>9__5_5; //Field offset: 0x30
		public static Func<IGrouping`2<String, UMPropertyDescriptor>, IGrouping`2<String, UMPropertyDescriptor>> <>9__5_6; //Field offset: 0x38
		public static Func<<>f__AnonymousType6`2<UMPropertyDescriptor, UMPropertyContext>, UMPropertyDescriptor> <>9__5_7; //Field offset: 0x40
		public static Func<<>f__AnonymousType6`2<UMPropertyDescriptor, UMPropertyContext>, UMPropertyContext> <>9__5_8; //Field offset: 0x48
		public static Func<UMPropertyContext, IEnumerable`1<UMPropertyDescriptor>> <>9__22_0; //Field offset: 0x50
		public static Func<UMPropertyContext, UMPropertyDescriptor, UMPropertyDescriptor> <>9__22_1; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<UMPropertyDescriptor> <.ctor>b__5_0(UMPropertyContext context) { }

		internal <>f__AnonymousType6<UMPropertyDescriptor, UMPropertyContext> <.ctor>b__5_1(UMPropertyContext context, UMPropertyDescriptor descriptor) { }

		internal IEnumerable<UMPropertyDescriptor> <.ctor>b__5_2(UMPropertyContext context) { }

		internal <>f__AnonymousType7<UMPropertyContext, UMPropertyDescriptor> <.ctor>b__5_3(UMPropertyContext context, UMPropertyDescriptor descriptor) { }

		internal string <.ctor>b__5_4(<>f__AnonymousType7<UMPropertyContext, UMPropertyDescriptor> <>h__TransparentIdentifier0) { }

		internal UMPropertyDescriptor <.ctor>b__5_5(<>f__AnonymousType7<UMPropertyContext, UMPropertyDescriptor> <>h__TransparentIdentifier0) { }

		internal IGrouping<String, UMPropertyDescriptor> <.ctor>b__5_6(IGrouping<String, UMPropertyDescriptor> group) { }

		internal UMPropertyDescriptor <.ctor>b__5_7(<>f__AnonymousType6<UMPropertyDescriptor, UMPropertyContext> item) { }

		internal UMPropertyContext <.ctor>b__5_8(<>f__AnonymousType6<UMPropertyDescriptor, UMPropertyContext> item) { }

		internal IEnumerable<UMPropertyDescriptor> <System.ComponentModel.ICustomTypeDescriptor.GetProperties>b__22_0(UMPropertyContext context) { }

		internal UMPropertyDescriptor <System.ComponentModel.ICustomTypeDescriptor.GetProperties>b__22_1(UMPropertyContext context, UMPropertyDescriptor descriptor) { }

	}

	private readonly UMPropertyContext[] contexts; //Field offset: 0x10
	private readonly IEnumerable<IGrouping`2<String, UMPropertyDescriptor>> grouping; //Field offset: 0x18
	private readonly Dictionary<UMPropertyDescriptor, UMPropertyContext> contextByDescriptor; //Field offset: 0x20
	private PropertyDescriptorCollection propertyDescriptorCollection; //Field offset: 0x28
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x30

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public UMPropertyContext[] Contexts
	{
		 get { } //Length: 5
	}

	private static UMPropertyContextGroup() { }

	public UMPropertyContextGroup(UMPropertyContext[] contexts) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void Context_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	public override void Dispose() { }

	public UMPropertyContext[] get_Contexts() { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

	private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

	private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

	private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

	private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

	private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

	private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

}

