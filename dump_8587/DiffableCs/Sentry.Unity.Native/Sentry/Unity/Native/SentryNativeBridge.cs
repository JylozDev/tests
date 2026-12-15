namespace Sentry.Unity.Native;

[Nullable(0)]
[NullableContext(1)]
internal static class SentryNativeBridge
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public IntPtr format; //Field offset: 0x10
		[Nullable(0)]
		public string message; //Field offset: 0x18
		public IntPtr args; //Field offset: 0x20

		public <>c__DisplayClass28_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_1
	{
		public int formattedLength; //Field offset: 0x10
		public VaListLinux64 argsStruct; //Field offset: 0x14
		[Nullable(0)]
		public <>c__DisplayClass28_0 CS$<>8__locals1; //Field offset: 0x30

		public <>c__DisplayClass28_1() { }

		internal void <nativeLogImpl>b__0(IntPtr argsPtr) { }

		internal void <nativeLogImpl>b__1(IntPtr buffer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_2
	{
		public IntPtr buffer; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass28_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass28_2() { }

		internal void <nativeLogImpl>b__2(IntPtr argsPtr) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_3
	{
		public int formattedLength; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass28_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass28_3() { }

		internal void <nativeLogImpl>b__3(IntPtr buffer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public T structure; //Field offset: 0x0
		[Nullable(0)]
		public Action<IntPtr> action; //Field offset: 0x0

		public <>c__DisplayClass34_0`1() { }

		internal void <WithMarshalledStruct>b__0(IntPtr ptr) { }

	}

	[NullableContext(0)]
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2), SetLastError = True)]
	private sealed class sentry_logger_function_t : MulticastDelegate
	{

		public sentry_logger_function_t(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int level, IntPtr message, IntPtr argsAddress, IntPtr userData, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int level, IntPtr message, IntPtr argsAddress, IntPtr userData) { }

	}

	[NullableContext(0)]
	private struct VaListLinux64
	{
		private uint gp_offset; //Field offset: 0x0
		private uint fp_offset; //Field offset: 0x4
		private IntPtr overflow_arg_area; //Field offset: 0x8
		private IntPtr reg_save_area; //Field offset: 0x10

	}

	private const string SentryLib = "sentry"; //Field offset: 0x0
	[Nullable(2)]
	private static IDiagnosticLogger Logger; //Field offset: 0x0
	private static bool UseLibC; //Field offset: 0x8
	private static bool IsWindows; //Field offset: 0x9

	internal static void AppHangHeartbeat() { }

	public static void Close() { }

	internal static string GetDatabasePath(SentryUnityOptions options, IApplication application = null) { }

	internal static bool HandleCrashedLastRun(SentryUnityOptions options) { }

	public static bool Init(SentryUnityOptions options) { }

	[MonoPInvokeCallback(typeof(sentry_logger_function_t))]
	private static void nativeLog(int cLevel, IntPtr format, IntPtr args, IntPtr userData) { }

	private static void nativeLogImpl(int cLevel, IntPtr format, IntPtr args, IntPtr userData) { }

	internal static void ReinstallBackend() { }

	private static void sentry_app_hang_heartbeat() { }

	private static int sentry_clear_crashed_last_run() { }

	private static int sentry_close() { }

	private static int sentry_get_crashed_last_run() { }

	private static int sentry_init(IntPtr options) { }

	private static IntPtr sentry_options_new() { }

	private static void sentry_options_set_app_hang_timeout(IntPtr options, ulong timeout) { }

	private static void sentry_options_set_attach_screenshot(IntPtr options, int attachScreenshot) { }

	private static void sentry_options_set_auto_session_tracking(IntPtr options, int debug) { }

	private static void sentry_options_set_database_path(IntPtr options, string path) { }

	private static void sentry_options_set_database_pathw(IntPtr options, string path) { }

	private static void sentry_options_set_debug(IntPtr options, int debug) { }

	private static void sentry_options_set_dsn(IntPtr options, string dsn) { }

	private static void sentry_options_set_enable_app_hang_tracking(IntPtr options, int enabled) { }

	private static void sentry_options_set_enable_logs(IntPtr options, int enable_logs) { }

	private static void sentry_options_set_enable_metrics(IntPtr options, int enable_metrics) { }

	private static void sentry_options_set_environment(IntPtr options, string environment) { }

	private static void sentry_options_set_logger(IntPtr options, sentry_logger_function_t logger, IntPtr userData) { }

	private static void sentry_options_set_release(IntPtr options, string release) { }

	private static void sentry_options_set_sample_rate(IntPtr options, double rate) { }

	private static void sentry_options_set_shutdown_timeout(IntPtr options, ulong shutdown_timeout) { }

	private static void sentry_reinstall_backend() { }

	private static int vsnprintf(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args) { }

	private static int vsnprintf_linux(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args) { }

	private static int vsnprintf_windows(IntPtr buffer, UIntPtr bufferSize, IntPtr format, IntPtr args) { }

	private static void WithAllocatedPtr(int size, Action<IntPtr> action) { }

	private static void WithMarshalledStruct(T structure, Action<IntPtr> action) { }

}

