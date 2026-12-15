namespace UMX3rdParty.UMXlibiglDLL;

public class LibiglDebugDLL
{
	private enum Color : int
	{
		red = 0,
		green = 1,
		blue = 2,
		black = 3,
		white = 4,
		yellow = 5,
		orange = 6,
	}

	private sealed class debugCallback : MulticastDelegate
	{

		public debugCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IntPtr request, int color, int size, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(IntPtr request, int color, int size) { }

	}


	public LibiglDebugDLL() { }

	public static void Init() { }

	[MonoPInvokeCallback(typeof(debugCallback))]
	private static void OnDebugCallback(IntPtr request, int color, int size) { }

	private static void RegisterDebugCallback(debugCallback cb) { }

}

