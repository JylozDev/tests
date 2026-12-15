namespace System.Web;

public sealed class HttpUtility
{
	private sealed class HttpQSCollection : NameValueCollection
	{

		public HttpQSCollection() { }

		public virtual string ToString() { }

	}


	private static int GetChar(string str, int offset, int length) { }

	private static int GetInt(byte b) { }

	public static string HtmlDecode(string s) { }

	public static NameValueCollection ParseQueryString(string query) { }

	public static NameValueCollection ParseQueryString(string query, Encoding encoding) { }

	internal static void ParseQueryString(string query, Encoding encoding, NameValueCollection result) { }

	public static string UrlDecode(string str, Encoding e) { }

	public static string UrlEncode(string str) { }

	public static string UrlEncode(string str, Encoding e) { }

	public static Byte[] UrlEncodeToBytes(Byte[] bytes, int offset, int count) { }

	private static void WriteCharBytes(IList buf, char ch, Encoding e) { }

}

