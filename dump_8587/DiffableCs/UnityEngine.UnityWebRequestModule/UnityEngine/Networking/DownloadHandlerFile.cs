namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerVFS.h")]
public sealed class DownloadHandlerFile : DownloadHandler
{

	public DownloadHandlerFile(string path, bool append) { }

	[NativeThrows]
	private static IntPtr Create(DownloadHandlerFile obj, string path, bool append) { }

	private static IntPtr Create_Injected(DownloadHandlerFile obj, ref ManagedSpanWrapper path, bool append) { }

	protected virtual Byte[] GetData() { }

	protected virtual NativeArray<Byte> GetNativeData() { }

	protected virtual string GetText() { }

	private void InternalCreateVFS(string path, bool append) { }

}

