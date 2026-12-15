namespace Game.Battle.Inventory.Slot;

public class InventoryItemCumulativeView : MonoBehaviour
{
	[SerializeField]
	private SlicedFilledImage _progressBar; //Field offset: 0x20
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x28

	public InventoryItemCumulativeView() { }

	public void SetProgress(int current, int max) { }

}

