//Type is in global namespace

public class AkLogger
{
	[UnmanagedFunctionPointer(CallingConvention::StdCall (3))]
	internal sealed class ErrorLoggerInteropDelegate : MulticastDelegate
	{

		public ErrorLoggerInteropDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(string message) { }

	}

	private static AkLogger ms_Instance; //Field offset: 0x0
	private ErrorLoggerInteropDelegate errorLoggerDelegate; //Field offset: 0x10

	public static AkLogger Instance
	{
		 get { } //Length: 78
	}

	private static AkLogger() { }

	private AkLogger() { }

	public static void Error(string message) { }

	protected virtual void Finalize() { }

	public static AkLogger get_Instance() { }

	public void Init() { }

	public static void Message(string message) { }

	public static void Warning(string message) { }

	[MonoPInvokeCallback(typeof(ErrorLoggerInteropDelegate))]
	public static void WwiseInternalLogError(string message) { }

}

