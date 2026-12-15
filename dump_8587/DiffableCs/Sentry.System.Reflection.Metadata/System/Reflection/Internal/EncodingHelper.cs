namespace System.Reflection.Internal;

[Extension]
internal static class EncodingHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Byte[] <.cctor>b__16_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public String_CreateStringFromEncoding createStringFromEncoding; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal string <LoadGetStringPlatform>b__0(Encoding encoding, Byte* bytes, int byteCount) { }

	}

	public sealed class Encoding_GetString : MulticastDelegate
	{

		public Encoding_GetString(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Encoding encoding, Byte* bytes, int byteCount, AsyncCallback callback, object object) { }

		public override string EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override string Invoke(Encoding encoding, Byte* bytes, int byteCount) { }

	}

	private sealed class String_CreateStringFromEncoding : MulticastDelegate
	{

		public String_CreateStringFromEncoding(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(Byte* bytes, int byteCount, Encoding encoding, AsyncCallback callback, object object) { }

		public override string EndInvoke(IAsyncResult result) { }

		public override string Invoke(Byte* bytes, int byteCount, Encoding encoding) { }

	}

	public const int PooledBufferSize = 200; //Field offset: 0x0
	private static readonly ObjectPool<Byte[]> s_pool; //Field offset: 0x0
	private static Encoding_GetString s_getStringPlatform; //Field offset: 0x8

	internal static bool TestOnly_LightUpEnabled
	{
		internal get { } //Length: 83
		internal set { } //Length: 149
	}

	private static EncodingHelper() { }

	private static Byte[] AcquireBuffer(int byteCount) { }

	[NullableContext(1)]
	public static string DecodeUtf8(Byte* bytes, int byteCount, Byte[] prefix, MetadataStringDecoder utf8Decoder) { }

	private static string DecodeUtf8Prefixed(Byte* bytes, int byteCount, Byte[] prefix, MetadataStringDecoder utf8Decoder) { }

	internal static bool get_TestOnly_LightUpEnabled() { }

	[Extension]
	[NullableContext(1)]
	public static string GetString(Encoding encoding, Byte* bytes, int byteCount) { }

	private static string GetStringPortable(Encoding encoding, Byte* bytes, int byteCount) { }

	private static string GetStringUsingCreateStringFromEncoding(String_CreateStringFromEncoding createStringFromEncoding, Byte* bytes, int byteCount, Encoding encoding) { }

	private static Encoding_GetString LoadGetStringPlatform() { }

	private static void ReleaseBuffer(Byte[] buffer) { }

	internal static void set_TestOnly_LightUpEnabled(bool value) { }

}

