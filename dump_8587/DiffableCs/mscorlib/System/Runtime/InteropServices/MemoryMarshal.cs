namespace System.Runtime.InteropServices;

public static class MemoryMarshal
{

	public static Span<Byte> AsBytes(Span<T> span) { }

	public static ReadOnlySpan<Byte> AsBytes(ReadOnlySpan<T> span) { }

	public static Memory<T> AsMemory(ReadOnlyMemory<T> memory) { }

	public static Span<TTo> Cast(Span<TFrom> span) { }

	public static ReadOnlySpan<TTo> Cast(ReadOnlySpan<TFrom> span) { }

	public static ReadOnlySpan<T> CreateReadOnlySpan(ref T reference, int length) { }

	public static Span<T> CreateSpan(ref T reference, int length) { }

	internal static T GetNonNullPinnableReference(Span<T> span) { }

	internal static T GetNonNullPinnableReference(ReadOnlySpan<T> span) { }

	public static T GetReference(Span<T> span) { }

	public static T GetReference(ReadOnlySpan<T> span) { }

	public static T Read(ReadOnlySpan<Byte> source) { }

	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T>& segment) { }

	public static bool TryGetMemoryManager(ReadOnlyMemory<T> memory, out TManager manager, out int start, out int length) { }

	public static bool TryGetString(ReadOnlyMemory<Char> memory, out string text, out int start, out int length) { }

	public static bool TryWrite(Span<Byte> destination, ref T value) { }

	public static void Write(Span<Byte> destination, ref T value) { }

}

