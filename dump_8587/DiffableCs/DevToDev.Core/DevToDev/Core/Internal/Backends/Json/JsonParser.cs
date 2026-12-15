namespace DevToDev.Core.Internal.Backends.Json;

internal sealed class JsonParser : IJsonParser
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public ExcludeEvents excludeEvents; //Field offset: 0x10
		public string userPropertiesJson; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal void <ParseConfigResponse>b__0(JObject excludeJsonObject) { }

		internal void <ParseConfigResponse>b__1(JObject userPropertiesJsonObject) { }

	}

	private const string TIMER_FOR_REQUEST = "timeForRequest"; //Field offset: 0x0
	private const string IDENTIFICATION_DEVICE_ID = "devtodevId"; //Field offset: 0x0
	private const string IDENTIFICATION_RETRY = "retryAfter"; //Field offset: 0x0
	private const string REPORT_MEMORY_SIZE = "reportMemorySize"; //Field offset: 0x0
	private const string USER_PROPERTIES = "userProperties"; //Field offset: 0x0
	private const string USER_COUNTING = "userCounting"; //Field offset: 0x0
	private const string EXCLUDE_ALL = "all"; //Field offset: 0x0
	private const string EXCLUDE_VERSION = "version"; //Field offset: 0x0
	private const string EXCLUDE_EVENTS = "excludeEvents"; //Field offset: 0x0
	private const string IDENTIFICATION_CROSS_PLATFORM_ID = "crossPlatformDevtodevId"; //Field offset: 0x0
	private const string EXCLUDE = "exclude"; //Field offset: 0x0
	private const string NUMBER_OF_CURRENCIES = "numberOfCurrencies"; //Field offset: 0x0
	private const string CURRENCY_AGGREGATION_TIMEOUT = "currencyAggregationTimeout"; //Field offset: 0x0
	private const string ALIVE_TIMEOUT = "aliveTimeout"; //Field offset: 0x0
	private const string SERVER_TIME = "serverTime"; //Field offset: 0x0
	private const string DEVTODEV_ID_TIMEOUT = "devtodevIdTimeout"; //Field offset: 0x0
	private const string SESSION_TIMEOUT = "sessionTimeout"; //Field offset: 0x0
	private const string EVENT_PARAMS_COUNT = "eventParamsCount"; //Field offset: 0x0
	private const string COUNT_FOR_REQUEST = "countForRequest"; //Field offset: 0x0
	private const string USER_CARD_KEY_COUNT = "userCardKeyCount"; //Field offset: 0x0
	private const string DEVTODEV_ID_TIMESTAMP = "devtodevIdTimestamp"; //Field offset: 0x0

	public JsonParser() { }

	public override BaseCertificateResponse ParseCertificateResponse(Response response) { }

	public override BaseConfig ParseConfigResponse(Response response) { }

	public override BaseResponse ParseGenericResponse(Response response) { }

	public override BaseResponse ParseIdentificationResponse(Response response) { }

	public override BaseReceiptValidationResponse ParseReceiptValidationResponse(Response response) { }

	public override BaseReportResult ParseReportResponse(Response response) { }

	private bool TryGetError(Response response, out ErrorResponse errorResponse) { }

}

