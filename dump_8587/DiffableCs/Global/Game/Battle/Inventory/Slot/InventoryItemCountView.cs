namespace Game.Battle.Inventory.Slot;

public class InventoryItemCountView : MonoBehaviour, IItemEnoughMoneyView
{
	[SerializeField]
	private TextMeshProUGUI _count; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _countPalette; //Field offset: 0x28
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x30
	private bool _isEnoughMoney; //Field offset: 0x38

	public InventoryItemCountView() { }

	public void ClearCount() { }

	public void SetCount(string textValue) { }

	public override void SetEnoughMoney(bool enable) { }

	private void UpdateColors() { }

}

