namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct StringHandle : IEquatable<StringHandle>
{
	public enum VirtualIndex : int
	{
		System_Runtime_WindowsRuntime = 0,
		System_Runtime = 1,
		System_ObjectModel = 2,
		System_Runtime_WindowsRuntime_UI_Xaml = 3,
		System_Runtime_InteropServices_WindowsRuntime = 4,
		System_Numerics_Vectors = 5,
		Dispose = 6,
		AttributeTargets = 7,
		AttributeUsageAttribute = 8,
		Color = 9,
		CornerRadius = 10,
		DateTimeOffset = 11,
		Duration = 12,
		DurationType = 13,
		EventHandler1 = 14,
		EventRegistrationToken = 15,
		Exception = 16,
		GeneratorPosition = 17,
		GridLength = 18,
		GridUnitType = 19,
		ICommand = 20,
		IDictionary2 = 21,
		IDisposable = 22,
		IEnumerable = 23,
		IEnumerable1 = 24,
		IList = 25,
		IList1 = 26,
		INotifyCollectionChanged = 27,
		INotifyPropertyChanged = 28,
		IReadOnlyDictionary2 = 29,
		IReadOnlyList1 = 30,
		KeyTime = 31,
		KeyValuePair2 = 32,
		Matrix = 33,
		Matrix3D = 34,
		Matrix3x2 = 35,
		Matrix4x4 = 36,
		NotifyCollectionChangedAction = 37,
		NotifyCollectionChangedEventArgs = 38,
		NotifyCollectionChangedEventHandler = 39,
		Nullable1 = 40,
		Plane = 41,
		Point = 42,
		PropertyChangedEventArgs = 43,
		PropertyChangedEventHandler = 44,
		Quaternion = 45,
		Rect = 46,
		RepeatBehavior = 47,
		RepeatBehaviorType = 48,
		Size = 49,
		System = 50,
		System_Collections = 51,
		System_Collections_Generic = 52,
		System_Collections_Specialized = 53,
		System_ComponentModel = 54,
		System_Numerics = 55,
		System_Windows_Input = 56,
		Thickness = 57,
		TimeSpan = 58,
		Type = 59,
		Uri = 60,
		Vector2 = 61,
		Vector3 = 62,
		Vector4 = 63,
		Windows_Foundation = 64,
		Windows_UI = 65,
		Windows_UI_Xaml = 66,
		Windows_UI_Xaml_Controls_Primitives = 67,
		Windows_UI_Xaml_Media = 68,
		Windows_UI_Xaml_Media_Animation = 69,
		Windows_UI_Xaml_Media_Media3D = 70,
		Count = 71,
	}

	private readonly uint _value; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 10
	}

	internal bool IsVirtual
	{
		internal get { } //Length: 10
	}

	internal uint RawValue
	{
		internal get { } //Length: 3
	}

	internal StringKind StringKind
	{
		internal get { } //Length: 6
	}

	private StringHandle(uint value) { }

	public override bool Equals(StringHandle other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	internal static StringHandle FromOffset(int heapOffset) { }

	internal static StringHandle FromVirtualIndex(VirtualIndex virtualIndex) { }

	internal static StringHandle FromWriterVirtualIndex(int virtualIndex) { }

	public bool get_IsNil() { }

	internal bool get_IsVirtual() { }

	internal uint get_RawValue() { }

	internal StringKind get_StringKind() { }

	public virtual int GetHashCode() { }

	internal int GetHeapOffset() { }

	internal VirtualIndex GetVirtualIndex() { }

	internal int GetWriterVirtualIndex() { }

	public static bool op_Equality(StringHandle left, StringHandle right) { }

	public static StringHandle op_Explicit(Handle handle) { }

	public static Handle op_Implicit(StringHandle handle) { }

	public static bool op_Inequality(StringHandle left, StringHandle right) { }

	internal StringHandle SuffixRaw(int prefixByteLength) { }

	internal StringHandle WithDotTermination() { }

	internal StringHandle WithWinRTPrefix() { }

}

