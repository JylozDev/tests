//Type is in global namespace

public class AkPlaylistArray : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	internal AkPlaylistArray(IntPtr cPtr, bool cMemoryOwn) { }

	public AkPlaylistArray() { }

	public AkPlaylistItem AddLast(AkPlaylistItem in_rItem) { }

	public AkPlaylistItem AddLast() { }

	public AkIterator Begin() { }

	public AKRESULT Copy(AkPlaylistArray in_rSource) { }

	public AkPlaylistItem Data() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public AkIterator End() { }

	public AkIterator Erase(AkIterator in_rIter) { }

	public void Erase(uint in_uIndex) { }

	public AkIterator EraseSwap(AkIterator in_rIter) { }

	public void EraseSwap(uint in_uIndex) { }

	public AkPlaylistItem Exists(AkPlaylistItem in_Item) { }

	protected virtual void Finalize() { }

	public AkIterator FindEx(AkPlaylistItem in_Item) { }

	internal static IntPtr getCPtr(AkPlaylistArray obj) { }

	public bool GrowArray(uint in_uGrowBy) { }

	public bool GrowArray() { }

	public AkPlaylistItem Insert(uint in_uIndex) { }

	public AkIterator Insert(AkIterator in_rIter) { }

	public bool IsEmpty() { }

	public bool IsGrowingAllowed() { }

	public AkPlaylistItem ItemAtIndex(uint uiIndex) { }

	public AkPlaylistItem Last() { }

	public uint Length() { }

	public AKRESULT Remove(AkPlaylistItem in_rItem) { }

	public void RemoveAll() { }

	public void RemoveLast() { }

	public AKRESULT RemoveSwap(AkPlaylistItem in_rItem) { }

	public AKRESULT Reserve(uint in_ulReserve) { }

	public uint Reserved() { }

	public AKRESULT ReserveExtra(uint in_ulReserve) { }

	public bool Resize(uint in_uiSize) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public void Term() { }

	public void Transfer(AkPlaylistArray in_rSource) { }

}

