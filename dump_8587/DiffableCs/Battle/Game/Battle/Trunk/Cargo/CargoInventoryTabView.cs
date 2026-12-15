namespace Game.Battle.Trunk.Cargo;

public class CargoInventoryTabView : MonoBehaviour
{
	[SerializeField]
	public List<CargoInventorySlotView> Slots; //Field offset: 0x20
	[SerializeField]
	private ScrollRect _scrollView; //Field offset: 0x28
	[SerializeField]
	private int _maxShowCellAmountOnScreen; //Field offset: 0x30

	public CargoInventoryTabView() { }

	public void ForceRebindToScrollbar(int count) { }

	public void SetCargoSlots() { }

}

