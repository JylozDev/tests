namespace UnityEngine;

[NativeHeader("Runtime/Export/Networking/Ping.bindings.h")]
public sealed class Ping
{
	public static class BindingsMarshaller
	{

		public static IntPtr ConvertToNative(Ping ping) { }

	}

	internal IntPtr m_Ptr; //Field offset: 0x10

	public bool isDone
	{
		 get { } //Length: 73
	}

	public int time
	{
		 get { } //Length: 81
	}

	public Ping(string address) { }

	[ThreadAndSerializationSafe]
	public void DestroyPing() { }

	protected virtual void Finalize() { }

	public bool get_isDone() { }

	public int get_time() { }

	private static int get_time_Injected(IntPtr _unity_self) { }

	[FreeFunction("CreatePing")]
	private static IntPtr Internal_Create(string address) { }

	private static IntPtr Internal_Create_Injected(ref ManagedSpanWrapper address) { }

	[FreeFunction("DestroyPing", IsThreadSafe = True)]
	private static void Internal_Destroy(IntPtr ptr) { }

	[NativeName("GetIsDone")]
	private bool Internal_IsDone() { }

	private static bool Internal_IsDone_Injected(IntPtr _unity_self) { }

}

