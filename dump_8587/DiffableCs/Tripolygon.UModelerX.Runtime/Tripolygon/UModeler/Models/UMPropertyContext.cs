namespace Tripolygon.UModeler.Models;

public sealed class UMPropertyContext : INotifyPropertyChanged, IDisposable, ICustomTypeDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UMPropertyDescriptor, String> <>9__5_0; //Field offset: 0x8
		public static Func<UMPropertyDescriptor, Type> <>9__5_1; //Field offset: 0x10
		public static Func<UMPropertyDescriptor, Int32> <>9__44_0; //Field offset: 0x18
		public static Func<Attribute, Boolean> <>9__45_1; //Field offset: 0x20
		public static Func<PropertyInfo, Boolean> <>9__45_0; //Field offset: 0x28
		public static Func<String, String> <>9__46_0; //Field offset: 0x30
		public static Func<UMPropertyDescriptor, String> <>9__46_1; //Field offset: 0x38
		public static Func<String, UMPropertyDescriptor, UMPropertyDescriptor> <>9__46_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__5_0(UMPropertyDescriptor item) { }

		internal Type <.ctor>b__5_1(UMPropertyDescriptor item) { }

		internal int <GetDescriptors>b__44_0(UMPropertyDescriptor item) { }

		internal string <GetDescriptorsByStaticProperty>b__46_0(string propertyName) { }

		internal string <GetDescriptorsByStaticProperty>b__46_1(UMPropertyDescriptor descriptor) { }

		internal UMPropertyDescriptor <GetDescriptorsByStaticProperty>b__46_2(string propertyName, UMPropertyDescriptor descriptor) { }

		internal bool <GetPureDescriptors>b__45_0(PropertyInfo item) { }

		internal bool <GetPureDescriptors>b__45_1(Attribute a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string propertyName; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <Commit>b__0(UMPropertyDescriptor item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public string propertyName; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <Update>b__0(UMPropertyDescriptor item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public UMPropertyDescriptor[] descriptors; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal IEnumerable<UMPropertyDescriptor> <GetDescriptors>b__1(UMPropertyDescriptor item) { }

	}

	[CompilerGenerated]
	private sealed class <GetDescriptorsByStaticProperty>d__46 : IEnumerable<UMPropertyDescriptor>, IEnumerable, IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UMPropertyDescriptor <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Type type; //Field offset: 0x28
		public Type <>3__type; //Field offset: 0x30
		private UMStaticPropertyAttribute[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40
		private UMPropertyDescriptor[] <>7__wrap3; //Field offset: 0x48
		private int <>7__wrap4; //Field offset: 0x50
		private IEnumerator<UMPropertyDescriptor> <>7__wrap5; //Field offset: 0x58

		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.Current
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
		public <GetDescriptorsByStaticProperty>d__46(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UMPropertyDescriptor> System.Collections.Generic.IEnumerable<Tripolygon.UModeler.Models.UMPropertyDescriptor>.GetEnumerator() { }

		[DebuggerHidden]
		private override UMPropertyDescriptor System.Collections.Generic.IEnumerator<Tripolygon.UModeler.Models.UMPropertyDescriptor>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <InitProperty>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public UMPropertyDescriptor descriptor; //Field offset: 0x28
		public UMPropertyContext <>4__this; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class EmptyPropertySerializer : IPropertySerializer
	{
		[CompilerGenerated]
		private static readonly EmptyPropertySerializer <Default>k__BackingField; //Field offset: 0x0

		public override bool CanWrite
		{
			 get { } //Length: 3
		}

		public static EmptyPropertySerializer Default
		{
			[CompilerGenerated]
			 get { } //Length: 78
		}

		private static EmptyPropertySerializer() { }

		public EmptyPropertySerializer() { }

		public override void DeleteValue(string key) { }

		public override bool get_CanWrite() { }

		[CompilerGenerated]
		public static EmptyPropertySerializer get_Default() { }

		public override object GetValue(string key, Type propertyType) { }

		public override void SetValue(string key, Type propertyType, object value) { }

	}

	private static readonly Dictionary<Type, UMPropertyDescriptor[]> descriptorsByType; //Field offset: 0x0
	private readonly Dictionary<String, UMPropertyDescriptor> descriptorByName; //Field offset: 0x10
	private readonly Type[] externalTypes; //Field offset: 0x18
	[CompilerGenerated]
	private readonly object <Instance>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Type <InstanceType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly UMPropertyDescriptorCollection <Descriptors>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPropertySerializer <PropertySerializer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x48
	private PropertyDescriptorCollection propertyDescriptorCollection; //Field offset: 0x50

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public UMPropertyDescriptorCollection Descriptors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public object Instance
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Type InstanceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPropertySerializer PropertySerializer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SupportsNotifyPropertyChanged
	{
		 get { } //Length: 65
	}

	private static UMPropertyContext() { }

	public UMPropertyContext(object instance) { }

	public UMPropertyContext(object instance, IPropertySerializer propertySerializer) { }

	private UMPropertyContext(object instance, UMPropertyDescriptor[] descriptors, IPropertySerializer propertySerializer) { }

	[CompilerGenerated]
	private bool <.ctor>b__5_2(Type item) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void AttachEvent() { }

	public void Commit() { }

	public void Commit(string propertyName) { }

	private void CommitProperty(UMPropertyDescriptor descriptor, object value) { }

	private void CommitProperty(UMPropertyDescriptor descriptor) { }

	private void DetachEvent() { }

	public override void Dispose() { }

	private void External_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public UMPropertyDescriptorCollection get_Descriptors() { }

	[CompilerGenerated]
	public object get_Instance() { }

	[CompilerGenerated]
	public Type get_InstanceType() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public IPropertySerializer get_PropertySerializer() { }

	public bool get_SupportsNotifyPropertyChanged() { }

	private static IEnumerable<UMPropertyDescriptor> GetDescriptors(object obj) { }

	[IteratorStateMachine(typeof(<GetDescriptorsByStaticProperty>d__46))]
	private static IEnumerable<UMPropertyDescriptor> GetDescriptorsByStaticProperty(Type type) { }

	public object GetPropertyOwner(UMPropertyDescriptor propertyDescriptor) { }

	private static IEnumerable<UMPropertyDescriptor> GetPureDescriptors(object obj) { }

	private void InitProperties() { }

	[AsyncStateMachine(typeof(<InitProperty>d__39))]
	private void InitProperty(UMPropertyDescriptor descriptor) { }

	private void InitPropertyByDefault(UMPropertyDescriptor descriptor) { }

	private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	private void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void Reset() { }

	public void Reset(IReadOnlyDictionary<String, Object> valueByName) { }

	public void ResetProperty(UMPropertyDescriptor descriptor) { }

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

	public void Update() { }

	public void Update(string propertyName) { }

	private void UpdateProperty(UMPropertyDescriptor descriptor) { }

}

