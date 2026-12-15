namespace Tripolygon.UModelerX.Runtime.MessagePack;

public static class LZ4MessagePackSerializer
{
	public const sbyte ExtensionTypeCode = 99; //Field offset: 0x0
	public const int NotCompressionSize = 64; //Field offset: 0x0

	public static Byte[] Decode(Stream stream, bool readStrict = false) { }

	public static Byte[] Decode(Byte[] bytes) { }

	public static Byte[] Decode(ArraySegment<Byte> bytes) { }

	public static Byte[] DecodeUnsafe(ArraySegment<Byte> bytes) { }

	public static Byte[] DecodeUnsafe(Byte[] bytes) { }

	public static T Deserialize(Stream stream, IFormatterResolver resolver) { }

	public static T Deserialize(Stream stream) { }

	public static T Deserialize(ArraySegment<Byte> bytes, IFormatterResolver resolver) { }

	public static T Deserialize(ArraySegment<Byte> bytes) { }

	public static T Deserialize(Byte[] bytes) { }

	public static T Deserialize(Stream stream, IFormatterResolver resolver, bool readStrict) { }

	public static T Deserialize(Byte[] bytes, IFormatterResolver resolver) { }

	public static T Deserialize(Stream stream, bool readStrict) { }

	private static T DeserializeCore(ArraySegment<Byte> bytes, IFormatterResolver resolver) { }

	private static int FillFromStream(Stream input, ref Byte[] buffer) { }

	public static Byte[] FromJson(string str) { }

	public static Byte[] FromJson(TextReader reader) { }

	public static Byte[] Serialize(T obj) { }

	public static void Serialize(Stream stream, T obj, IFormatterResolver resolver) { }

	public static void Serialize(Stream stream, T obj) { }

	public static Byte[] Serialize(T obj, IFormatterResolver resolver) { }

	private static ArraySegment<Byte> SerializeCore(T obj, IFormatterResolver resolver) { }

	public static int SerializeToBlock(ref Byte[] bytes, int offset, T obj, IFormatterResolver resolver) { }

	public static string ToJson(T obj) { }

	public static string ToJson(T obj, IFormatterResolver resolver) { }

	public static string ToJson(Byte[] bytes) { }

	private static int ToJsonCore(Byte[] bytes, int offset, StringBuilder builder) { }

	public static Byte[] ToLZ4Binary(ArraySegment<Byte> messagePackBinary) { }

	private static ArraySegment<Byte> ToLZ4BinaryCore(ArraySegment<Byte> serializedData) { }

	private static void WriteJsonString(string value, StringBuilder builder) { }

}

