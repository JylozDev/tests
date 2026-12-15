namespace DevToDev.Core.Internal.Networks.Utils;

internal sealed class UriBuilder : IUriBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, String>, String> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <BuildQuery>b__9_0(KeyValuePair<String, String> x) { }

	}

	private readonly Dictionary<String, String> queryParameters; //Field offset: 0x10
	private readonly List<String> pathSegments; //Field offset: 0x18
	private string rootUrl; //Field offset: 0x20

	public UriBuilder(string rootUrl) { }

	public override void AppendPathSegment(string pathSegment) { }

	private string BuildPath() { }

	private string BuildQuery() { }

	public override Uri BuildUri() { }

	public override void SetQueryParameter(string key, object value) { }

	public override void SetRootUrl(string rootUrl) { }

}

