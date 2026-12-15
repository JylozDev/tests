namespace Game.Battle.Inventory.Slot;

public class InventoryItemCollectionView : MonoBehaviour
{
	private enum ProgressStatus : int
	{
		Progress = 0,
		Complete = 1,
	}

	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x20
	[SerializeField]
	private StateGroup _progressState; //Field offset: 0x28
	private int _count; //Field offset: 0x30
	private int _needCount; //Field offset: 0x34

	public InventoryItemCollectionView() { }

	public void SetCount(int count, int needCount) { }

}

