//Type is in global namespace

public class AkCallbackSerializer : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	internal AkCallbackSerializer(IntPtr cPtr, bool cMemoryOwn) { }

	public AkCallbackSerializer() { }

	public static AKRESULT AudioSourceChangeCallbackFunc(bool in_bOtherAudioPlaying, object in_pCookie) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public static void FreeXmlTranslatorHandle(string in_xmlFilePath, uint in_msXmlTranslatorTimeout) { }

	internal static IntPtr getCPtr(AkCallbackSerializer obj) { }

	public static AKRESULT Init() { }

	public static IntPtr Lock() { }

	internal override void setCPtr(IntPtr cPtr) { }

	public static void SetLocalOutput(uint in_uErrorLevel, string in_ip, uint in_port, string in_xmlFilePath, uint in_msXmlTranslatorTimeout, uint in_msWaapiTranslatorTimeout) { }

	public static void Term() { }

	public static void Unlock() { }

}

