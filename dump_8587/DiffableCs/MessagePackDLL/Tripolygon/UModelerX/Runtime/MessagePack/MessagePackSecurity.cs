namespace Tripolygon.UModelerX.Runtime.MessagePack;

public class MessagePackSecurity
{
	private class CollisionResistantHasher : IEqualityComparer<T>, IEqualityComparer
	{
		internal static readonly CollisionResistantHasher<T> Instance; //Field offset: 0x0

		private static CollisionResistantHasher`1() { }

		public CollisionResistantHasher`1() { }

		public override bool Equals(T x, T y) { }

		public override int GetHashCode(object obj) { }

		public override int GetHashCode(T value) { }

		private override bool System.Collections.IEqualityComparer.Equals(object x, object y) { }

	}

	private class DateTimeEqualityComparer : CollisionResistantHasher<DateTime>
	{
		internal static readonly DateTimeEqualityComparer Instance; //Field offset: 0x0

		private static DateTimeEqualityComparer() { }

		public DateTimeEqualityComparer() { }

		public virtual int GetHashCode(DateTime value) { }

	}

	private class DateTimeOffsetEqualityComparer : CollisionResistantHasher<DateTimeOffset>
	{
		internal static readonly DateTimeOffsetEqualityComparer Instance; //Field offset: 0x0

		private static DateTimeOffsetEqualityComparer() { }

		public DateTimeOffsetEqualityComparer() { }

		public virtual int GetHashCode(DateTimeOffset value) { }

	}

	private class DoubleEqualityComparer : CollisionResistantHasher<Double>
	{
		internal static readonly DoubleEqualityComparer Instance; //Field offset: 0x0

		private static DoubleEqualityComparer() { }

		public DoubleEqualityComparer() { }

		public virtual int GetHashCode(double value) { }

	}

	private class GuidEqualityComparer : CollisionResistantHasher<Guid>
	{
		internal static readonly GuidEqualityComparer Instance; //Field offset: 0x0

		private static GuidEqualityComparer() { }

		public GuidEqualityComparer() { }

		public virtual int GetHashCode(Guid value) { }

	}

	private class Int64EqualityComparer : CollisionResistantHasher<Int64>
	{
		internal static readonly Int64EqualityComparer Instance; //Field offset: 0x0

		private static Int64EqualityComparer() { }

		public Int64EqualityComparer() { }

		public virtual int GetHashCode(long value) { }

	}

	private class ObjectFallbackEqualityComparer : IEqualityComparer<Object>, IEqualityComparer
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal bool <.cctor>b__8_0(MethodInfo m) { }

		}

		private static readonly Object[] EmptyObjectArray; //Field offset: 0x0
		private static readonly MethodInfo GetHashCollisionResistantEqualityComparerOpenGenericMethod; //Field offset: 0x8
		private readonly MessagePackSecurity security; //Field offset: 0x10
		private readonly ThreadsafeTypeKeyHashTable<IEqualityComparer> equalityComparerCache; //Field offset: 0x18

		private static ObjectFallbackEqualityComparer() { }

		internal ObjectFallbackEqualityComparer(MessagePackSecurity security) { }

		public override int GetHashCode(object value) { }

		private override bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y) { }

		private override bool System.Collections.IEqualityComparer.Equals(object x, object y) { }

	}

	internal struct ObjectGraphDepthStep : IDisposable
	{
		private readonly bool active; //Field offset: 0x0

		internal ObjectGraphDepthStep(bool active) { }

		public override void Dispose() { }

	}

	private class SingleEqualityComparer : CollisionResistantHasher<Single>
	{
		internal static readonly SingleEqualityComparer Instance; //Field offset: 0x0

		private static SingleEqualityComparer() { }

		public SingleEqualityComparer() { }

		public virtual int GetHashCode(float value) { }

	}

	private class StringEqualityComparer : CollisionResistantHasher<String>
	{
		internal static readonly StringEqualityComparer Instance; //Field offset: 0x0

		private static StringEqualityComparer() { }

		public StringEqualityComparer() { }

		public virtual int GetHashCode(string value) { }

	}

	private class UInt64EqualityComparer : CollisionResistantHasher<UInt64>
	{
		internal static readonly UInt64EqualityComparer Instance; //Field offset: 0x0

		private static UInt64EqualityComparer() { }

		public UInt64EqualityComparer() { }

		public virtual int GetHashCode(ulong value) { }

	}

	private static readonly ThreadLocal<Int32> ObjectGraphDepth; //Field offset: 0x0
	public static readonly MessagePackSecurity TrustedData; //Field offset: 0x8
	public static readonly MessagePackSecurity UntrustedData; //Field offset: 0x10
	public static MessagePackSecurity Active; //Field offset: 0x18
	private readonly ObjectFallbackEqualityComparer objectFallbackEqualityComparer; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HashCollisionResistant>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <MaximumObjectGraphDepth>k__BackingField; //Field offset: 0x1C

	public private bool HashCollisionResistant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int MaximumObjectGraphDepth
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static MessagePackSecurity() { }

	private MessagePackSecurity() { }

	protected MessagePackSecurity(MessagePackSecurity copyFrom) { }

	protected override MessagePackSecurity Clone() { }

	public static ObjectGraphDepthStep DepthStep() { }

	[CompilerGenerated]
	public bool get_HashCollisionResistant() { }

	[CompilerGenerated]
	public int get_MaximumObjectGraphDepth() { }

	public IEqualityComparer<T> GetEqualityComparer() { }

	public IEqualityComparer GetEqualityComparer() { }

	protected override IEqualityComparer<T> GetHashCollisionResistantEqualityComparer() { }

	protected override IEqualityComparer GetHashCollisionResistantEqualityComparer() { }

	[CompilerGenerated]
	private void set_HashCollisionResistant(bool value) { }

	[CompilerGenerated]
	private void set_MaximumObjectGraphDepth(int value) { }

	public MessagePackSecurity WithHashCollisionResistant(bool hashCollisionResistant) { }

	public MessagePackSecurity WithMaximumObjectGraphDepth(int maximumObjectGraphDepth) { }

}

