namespace DevToDev.Core.Internal.Backends;

internal sealed class Backend : IBackend
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BaseReportResult> <>9__6_2; //Field offset: 0x8
		public static Func<BaseConfig> <>9__7_2; //Field offset: 0x10
		public static Func<BaseResponse> <>9__8_2; //Field offset: 0x18
		public static Func<BaseReceiptValidationResponse> <>9__9_2; //Field offset: 0x20
		public static Func<BaseResponse> <>9__11_2; //Field offset: 0x28
		public static Func<BaseResponse> <>9__12_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal BaseResponse <RequestABTestConfig>b__11_2() { }

		internal BaseResponse <RequestABTestsInvolvedExperiments>b__12_2() { }

		internal BaseConfig <RequestConfig>b__7_2() { }

		internal BaseResponse <RequestIdentification>b__8_2() { }

		internal BaseReceiptValidationResponse <RequestReceiptValidation>b__9_2() { }

		internal BaseReportResult <SendReport>b__6_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public string appKey; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public Versions versions; //Field offset: 0x28
		public BackendUserCard userCard; //Field offset: 0x30

		public <>c__DisplayClass11_0() { }

		internal void <RequestABTestConfig>b__0(IRequestBuilder rb) { }

		internal BaseResponse <RequestABTestConfig>b__1(Response response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public string appKey; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public ABTestsSuitableExperiment[] suitableExperiments; //Field offset: 0x28

		public <>c__DisplayClass12_0() { }

		internal void <RequestABTestsInvolvedExperiments>b__0(IRequestBuilder rb) { }

		internal BaseResponse <RequestABTestsInvolvedExperiments>b__1(Response response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public string appKey; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public Package package; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <SendReport>b__0(IRequestBuilder rb) { }

		internal BaseReportResult <SendReport>b__1(Response response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public string appKey; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public Versions versions; //Field offset: 0x28

		public <>c__DisplayClass7_0() { }

		internal void <RequestConfig>b__0(IRequestBuilder rb) { }

		internal BaseConfig <RequestConfig>b__1(Response response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string appKey; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public int attempt; //Field offset: 0x20
		public Identifiers identifiers; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal void <RequestIdentification>b__0(IRequestBuilder rb) { }

		internal BaseResponse <RequestIdentification>b__1(Response response) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public string applicationId; //Field offset: 0x10
		public Backend <>4__this; //Field offset: 0x18
		public string receipt; //Field offset: 0x20
		public string certificate; //Field offset: 0x28
		public string deviceId; //Field offset: 0x30

		public <>c__DisplayClass9_0() { }

		internal void <RequestReceiptValidation>b__0(IRequestBuilder rb) { }

		internal BaseReceiptValidationResponse <RequestReceiptValidation>b__1(Response response) { }

	}

	[CompilerGenerated]
	private struct <ExecuteWithHostFallback>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Backend <>4__this; //Field offset: 0x0
		public Action<IRequestBuilder> requestBuilder; //Field offset: 0x0
		public string requestBuilderError; //Field offset: 0x0
		public Func<T> fallbackResult; //Field offset: 0x0
		public Func<Response, T> handleResponse; //Field offset: 0x0
		private string <activeHost>5__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Response> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestCertificate>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<BaseCertificateResponse> <>t__builder; //Field offset: 0x8
		public string certificateId; //Field offset: 0x20
		public Backend <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Response> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RetryOnNextHost>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public Backend <>4__this; //Field offset: 0x0
		public string failedHost; //Field offset: 0x0
		public string requestBuilderError; //Field offset: 0x0
		public Action<IRequestBuilder> requestBuilder; //Field offset: 0x0
		public Func<Response, T> handleResponse; //Field offset: 0x0
		public Func<T> fallbackResult; //Field offset: 0x0
		public string responseError; //Field offset: 0x0
		private ConfiguredTaskAwaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum ResponseAction : int
	{
		Proceed = 0,
		Retry = 1,
		NoInternet = 2,
	}

	private const int LEGAL_REASONS_STATUS_CODE = 451; //Field offset: 0x0
	private readonly INetwork network; //Field offset: 0x10
	private readonly IHostResolver hostResolver; //Field offset: 0x18
	private readonly IJsonParser jsonParser; //Field offset: 0x20
	private readonly IContentBuilder contentBuilder; //Field offset: 0x28

	public Backend(INetwork network, IHostResolver hostResolver, IJsonParser jsonParser, IContentBuilder contentBuilder) { }

	private static ResponseAction ClassifyResponse(Response response) { }

	[AsyncStateMachine(typeof(<ExecuteWithHostFallback>d__16`1))]
	private Task<T> ExecuteWithHostFallback(string requestBuilderError, Action<IRequestBuilder> requestBuilder, Func<Response, T> handleResponse, Func<T> fallbackResult) { }

	private static bool IsNoInternetMessage(string description) { }

	public override Task<BaseResponse> RequestABTestConfig(string appKey, Identifiers identifiers, Versions versions, BackendUserCard userCard) { }

	public override Task<BaseResponse> RequestABTestsInvolvedExperiments(string appKey, Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments) { }

	[AsyncStateMachine(typeof(<RequestCertificate>d__10))]
	public override Task<BaseCertificateResponse> RequestCertificate(string certificateId) { }

	public override Task<BaseConfig> RequestConfig(string appKey, Identifiers identifiers, Versions versions) { }

	public override Task<BaseResponse> RequestIdentification(string appKey, int attempt, Identifiers identifiers) { }

	public override Task<BaseReceiptValidationResponse> RequestReceiptValidation(string receipt, string certificate, string applicationId, string deviceId) { }

	[AsyncStateMachine(typeof(<RetryOnNextHost>d__17`1))]
	private Task<T> RetryOnNextHost(string failedHost, string requestBuilderError, Action<IRequestBuilder> requestBuilder, Func<Response, T> handleResponse, Func<T> fallbackResult, string responseError) { }

	public override Task<BaseReportResult> SendReport(string appKey, Identifiers identifiers, Package package) { }

}

