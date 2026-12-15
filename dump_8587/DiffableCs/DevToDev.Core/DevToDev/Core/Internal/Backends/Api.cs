namespace DevToDev.Core.Internal.Backends;

internal static class Api
{
	internal static class ABTests
	{
		public const string CONFIG_ENDPOINT = "remoteconfig/get"; //Field offset: 0x0
		public const string OFFER_ENDPOINT = "remoteconfig/offer"; //Field offset: 0x0

	}

	internal static class Certificate
	{
		public const string DOMAIN = "https://go.microsoft.com"; //Field offset: 0x0
		public const string FWLINK_PATH_SEGMENT = "fwlink"; //Field offset: 0x0
		public const string LINK_ID_QUERY_PARAMETER_KEY = "LinkId"; //Field offset: 0x0
		public const string LINK_ID_QUERY_PARAMETER_VALUE = "246509"; //Field offset: 0x0
		public const string CERTIFICATE_ID_QUERY_PARAMETER_KEY = "cid"; //Field offset: 0x0

	}

	internal static class ReceiptValidation
	{
		public const string ENDPOINT = "verify/payment"; //Field offset: 0x0
		public const string PARAMETER_APP_ID = "appId"; //Field offset: 0x0

	}

	public const string PRIMARY_HOST = "https://statgw.devtodev.com"; //Field offset: 0x0
	public const string API_VERSION = "v2"; //Field offset: 0x0
	public const string ANALYTICS_PATH_SEGMENT = "analytics"; //Field offset: 0x0
	public const string CONFIG_PATH_SEGMENT = "config"; //Field offset: 0x0
	public const string REPORT_PATH_SEGMENT = "report"; //Field offset: 0x0
	public const string IDENTIFICATION_PATH_SEGMENT = "identification"; //Field offset: 0x0
	public const string APP_ID_QUERY_PARAMETER = "appId"; //Field offset: 0x0
	[CompilerGenerated]
	private static string <DebugUrlRoot>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static string <DebugUrlSegment>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static String[] <FallbackProxyUrls>k__BackingField; //Field offset: 0x10

	public static string DebugUrlRoot
	{
		[CompilerGenerated]
		 get { } //Length: 78
		[CompilerGenerated]
		 set { } //Length: 105
	}

	public static string DebugUrlSegment
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	public static String[] FallbackProxyUrls
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		 set { } //Length: 110
	}

	private static Api() { }

	[CompilerGenerated]
	public static string get_DebugUrlRoot() { }

	[CompilerGenerated]
	public static string get_DebugUrlSegment() { }

	[CompilerGenerated]
	public static String[] get_FallbackProxyUrls() { }

	[CompilerGenerated]
	public static void set_DebugUrlRoot(string value) { }

	[CompilerGenerated]
	public static void set_DebugUrlSegment(string value) { }

	[CompilerGenerated]
	public static void set_FallbackProxyUrls(String[] value) { }

}

