namespace Models.Utils.Data;

[Extension]
public static class StringDataExtension
{

	[Extension]
	public static bool TryReadNullableString(IBinaryReadStream stream, out string value) { }

	[Extension]
	public static bool TryReadNullableString(IBinaryReadStream stream, out string value, int maxLength) { }

	[Extension]
	public static void WriteNullableString(IBinaryWriteStream stream, string value) { }

	[Extension]
	public static void WriteNullableString(IBinaryWriteStream stream, string value, int maxLength) { }

}

