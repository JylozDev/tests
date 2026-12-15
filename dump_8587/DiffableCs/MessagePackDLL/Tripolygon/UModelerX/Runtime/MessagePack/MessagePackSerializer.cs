namespace Tripolygon.UModelerX.Runtime.MessagePack;

public static class MessagePackSerializer
{
	private static IFormatterResolver defaultResolver; //Field offset: 0x0

	public static IFormatterResolver DefaultResolver
	{
		 get { } //Length: 163
	}

	public static bool IsInitialized
	{
		 get { } //Length: 58
	}

	public static T Deserialize(Stream stream) { }

	public static T Deserialize(Byte[] bytes, int offset, IFormatterResolver resolver, out int readSize) { }

	public static T Deserialize(Stream stream, IFormatterResolver resolver, bool readStrict) { }

	public static T Deserialize(Stream stream, bool readStrict) { }

	public static T Deserialize(Stream stream, IFormatterResolver resolver) { }

	public static T Deserialize(Byte[] bytes) { }

	public static T Deserialize(Byte[] bytes, IFormatterResolver resolver) { }

	public static T Deserialize(ArraySegment<Byte> bytes) { }

	public static T Deserialize(ArraySegment<Byte> bytes, IFormatterResolver resolver) { }

	private static int FillFromStream(Stream input, ref Byte[] buffer) { }

	public static Byte[] FromJson(TextReader reader) { }

	public static Byte[] FromJson(string str) { }

	private static uint FromJsonCore(TinyJsonReader jr, ref Byte[] binary, ref int offset) { }

	internal static ArraySegment<Byte> FromJsonUnsafe(TextReader reader) { }

	public static IFormatterResolver get_DefaultResolver() { }

	public static bool get_IsInitialized() { }

	public static int Serialize(ref Byte[] bytes, int offset, T value, IFormatterResolver resolver) { }

	public static void Serialize(Stream stream, T obj, IFormatterResolver resolver) { }

	public static void Serialize(Stream stream, T obj) { }

	public static Byte[] Serialize(T obj, IFormatterResolver resolver) { }

	public static Byte[] Serialize(T obj) { }

	public static ArraySegment<Byte> SerializeUnsafe(T obj, IFormatterResolver resolver) { }

	public static ArraySegment<Byte> SerializeUnsafe(T obj) { }

	public static void SetDefaultResolver(IFormatterResolver resolver) { }

	public static string ToJson(T obj) { }

	public static string ToJson(T obj, IFormatterResolver resolver) { }

	public static string ToJson(Byte[] bytes) { }

	private static int ToJsonCore(Byte[] bytes, int offset, StringBuilder builder) { }

	private static void WriteJsonString(string value, StringBuilder builder) { }

}

