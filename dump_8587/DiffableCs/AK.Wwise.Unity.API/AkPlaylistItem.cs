//Type is in global namespace

public class AkPlaylistItem : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint audioNodeID
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int msDelay
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public IntPtr pCustomInfo
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public IntPtr pExternalSrcs
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	internal AkPlaylistItem(IntPtr cPtr, bool cMemoryOwn) { }

	public AkPlaylistItem() { }

	public AkPlaylistItem(AkPlaylistItem in_rCopy) { }

	public AkPlaylistItem Assign(AkPlaylistItem in_rCopy) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_audioNodeID() { }

	public int get_msDelay() { }

	public IntPtr get_pCustomInfo() { }

	public IntPtr get_pExternalSrcs() { }

	internal static IntPtr getCPtr(AkPlaylistItem obj) { }

	public bool IsEqualTo(AkPlaylistItem in_rCopy) { }

	public void set_audioNodeID(uint value) { }

	public void set_msDelay(int value) { }

	public void set_pCustomInfo(IntPtr value) { }

	public void set_pExternalSrcs(IntPtr value) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public AKRESULT SetExternalSources(uint in_nExternalSrc, AkExternalSourceInfoArray in_pExternalSrc) { }

}

