namespace Models.Utils.Data;

[Extension]
public static class ReferenceDataExtension
{

	[Extension]
	public static bool TryReadNullableReference(IBinaryReadStream stream, ReadOnlyEnum<T> enum, out T value) { }

	[Extension]
	public static bool TryReadReference(IBinaryReadStream stream, ReadOnlyEnum<T> enum, out T value) { }

	[Extension]
	public static void WriteNullableReference(IBinaryWriteStream stream, ReadOnlyEnum<T> enum, T value) { }

	[Extension]
	public static void WriteReference(IBinaryWriteStream stream, ReadOnlyEnum<T> enum, T value) { }

}

