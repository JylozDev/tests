namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class FormRequestPayloadExtractor : BaseRequestPayloadExtractor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IEnumerable`1<String>>, String> <>9__2_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, IEnumerable`1<String>>, IEnumerable`1<String>> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <DoExtractPayLoad>b__2_0(KeyValuePair<String, IEnumerable`1<String>> k) { }

		[NullableContext(0)]
		internal IEnumerable<String> <DoExtractPayLoad>b__2_1(KeyValuePair<String, IEnumerable`1<String>> v) { }

	}

	private const string SupportedContentType = "application/x-www-form-urlencoded"; //Field offset: 0x0

	public FormRequestPayloadExtractor() { }

	protected virtual object DoExtractPayLoad(IHttpRequest request) { }

	protected virtual bool IsSupported(IHttpRequest request) { }

}

