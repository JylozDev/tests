//Type is in global namespace

public class AkIterator : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkPlaylistItem pItem
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	internal AkIterator(IntPtr cPtr, bool cMemoryOwn) { }

	public AkIterator() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkPlaylistItem get_pItem() { }

	internal static IntPtr getCPtr(AkIterator obj) { }

	public AkPlaylistItem GetItem() { }

	public bool IsDifferentFrom(AkIterator in_rOp) { }

	public bool IsEqualTo(AkIterator in_rOp) { }

	public AkIterator NextIter() { }

	public AkIterator PrevIter() { }

	public void set_pItem(AkPlaylistItem value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

