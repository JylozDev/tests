namespace Tripolygon.UModelerX.Runtime;

public abstract class EdElemPool
{
	[SerializeField]
	protected int arrayValidSize; //Field offset: 0x10
	[SerializeField]
	protected int revivalCount; //Field offset: 0x14
	[SerializeField]
	protected EdElemHeader[] headers; //Field offset: 0x18
	[SerializeField]
	private EdPoolStack deadElemStack; //Field offset: 0x20

	public int ArrayCapacity
	{
		 get { } //Length: 26
	}

	protected abstract int ArrayOldCapacity
	{
		 get { } //Length: 0
	}

	protected EdPoolStack DeadElemStack
	{
		 get { } //Length: 5
	}

	internal EdElemHeader[] Headers
	{
		internal get { } //Length: 5
	}

	public EdElemPool() { }

	public void AddCapaticy(int addCapacity, bool keepData = true) { }

	internal T[] AllocArray(T[] array, int size, bool keepData) { }

	public void AllocHeap(int size, bool keepData = true) { }

	protected void ClearAndReduceSize(int reducedSize) { }

	public void Clone(EdElemPool destPool) { }

	public void Copy(EdElemPool destPool) { }

	public Int32[] CreateOffsetBufferByDeadElems() { }

	public override void Empty() { }

	protected int FindDeadElemID() { }

	public int get_ArrayCapacity() { }

	protected abstract int get_ArrayOldCapacity() { }

	protected EdPoolStack get_DeadElemStack() { }

	internal EdElemHeader[] get_Headers() { }

	public int GetAliveElemCount() { }

	protected int GetArrayCapacity() { }

	public int GetArrayLastIndex() { }

	public EdElemHeader GetElemHeaderRef(int id) { }

	protected int GetNewSize() { }

	private bool HasValidDeadStackEntry(int id) { }

	protected void InitHeader(int id, bool alive) { }

	protected void Initialize(int capacity = 0) { }

	internal bool IsAlive(int id) { }

	public int IssueID() { }

	public bool IsUsed() { }

	public bool IsValid(int id) { }

	public void Kill(int id) { }

	public override void OnAfterDeserialize() { }

	protected override void OnAllocHeap(int size, bool keepData) { }

	public void ResetArrayLastIndex() { }

	public void Revive(int id) { }

	public void SetArrayValidSize(int size) { }

	protected void SetNewSize() { }

	public void UpdateElementHeader(EdElemHeader header) { }

	public void UpdateElementHeaders(List<EdElemHeader> headers) { }

}

