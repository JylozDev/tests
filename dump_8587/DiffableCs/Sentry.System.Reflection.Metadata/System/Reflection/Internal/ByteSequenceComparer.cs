namespace System.Reflection.Internal;

internal sealed class ByteSequenceComparer : IEqualityComparer<Byte[]>, IEqualityComparer<ImmutableArray`1<Byte>>
{
	[Nullable(1)]
	internal static readonly ByteSequenceComparer Instance; //Field offset: 0x0

	private static ByteSequenceComparer() { }

	private ByteSequenceComparer() { }

	internal static bool Equals(ImmutableArray<Byte> x, ImmutableArray<Byte> y) { }

	[NullableContext(1)]
	internal static bool Equals(Byte[] left, int leftStart, Byte[] right, int rightStart, int length) { }

	[NullableContext(2)]
	internal static bool Equals(Byte[] left, Byte[] right) { }

	[NullableContext(1)]
	internal static int GetHashCode(Byte[] x) { }

	internal static int GetHashCode(ImmutableArray<Byte> x) { }

	private override bool System.Collections.Generic.IEqualityComparer<System.Byte[]>.Equals(Byte[] x, Byte[] y) { }

	private override int System.Collections.Generic.IEqualityComparer<System.Byte[]>.GetHashCode(Byte[] x) { }

	private override bool System.Collections.Generic.IEqualityComparer<System.Collections.Immutable.ImmutableArray<System.Byte>>.Equals(ImmutableArray<Byte> x, ImmutableArray<Byte> y) { }

	private override int System.Collections.Generic.IEqualityComparer<System.Collections.Immutable.ImmutableArray<System.Byte>>.GetHashCode(ImmutableArray<Byte> x) { }

}

