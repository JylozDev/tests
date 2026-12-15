namespace Game.Battle.Entities.Player.Models;

public class PopupDamageModel
{
	private const int _maxPopups = 32; //Field offset: 0x0
	private readonly Stack<Int32> _addedPopups; //Field offset: 0x10
	private readonly List<Int32> _removedPopups; //Field offset: 0x18
	private readonly Queue<Int32> _activePopups; //Field offset: 0x20
	private readonly Stack<Int32> _freePopups; //Field offset: 0x28
	private readonly PopupData[] _popups; //Field offset: 0x30
	[CompilerGenerated]
	private readonly StackEnumeratorNonAlloc<Int32> <Added>k__BackingField; //Field offset: 0x38

	public StackEnumeratorNonAlloc<Int32> Added
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RemovedCount
	{
		 get { } //Length: 60
	}

	public PopupDamageModel() { }

	public void Clear() { }

	public PopupData Get(int index) { }

	[CompilerGenerated]
	public StackEnumeratorNonAlloc<Int32> get_Added() { }

	public int get_RemovedCount() { }

	public int GetRemovedFromIndex(int index) { }

	public void MoveAddedToActive() { }

	public void RemoveFirstActive() { }

	public bool TryAdd(out int index) { }

	public bool TryGetFirstActive(out int index) { }

}

