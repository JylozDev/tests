//Type is in global namespace

public class AkPlaylist : AkPlaylistArray
{
	private IntPtr swigCPtr; //Field offset: 0x20

	internal AkPlaylist(IntPtr cPtr, bool cMemoryOwn) { }

	public AkPlaylist() { }

	protected virtual void Dispose(bool disposing) { }

	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources) { }

	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo, uint in_cExternals) { }

	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, IntPtr in_pCustomInfo) { }

	public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay) { }

	public AKRESULT Enqueue(uint in_audioNodeID) { }

	internal static IntPtr getCPtr(AkPlaylist obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

