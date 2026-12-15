namespace Game.Battle.Inventory.Slot;

public class InventoryItemAmmoView : MonoBehaviour, IItemEnoughMoneyView
{
	[SerializeField]
	private TextMeshProUGUI _ammoCount; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _ammoPalette; //Field offset: 0x28
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x30
	[SerializeField]
	private ColorStyleViewDescription _notEnoughMoneyStyle; //Field offset: 0x38
	private bool _isEnoughMoney; //Field offset: 0x40
	private int _ammoCountValue; //Field offset: 0x44
	private Nullable<Boolean> _isShow; //Field offset: 0x48

	public InventoryItemAmmoView() { }

	public void Hide() { }

	public void Reset() { }

	public void SetAmmoCount(int value, string ammoSymbol, ItemAmmoType itemAmmoType) { }

	public override void SetEnoughMoney(bool enable) { }

	private void UpdateColorsAndEnabled() { }

}

