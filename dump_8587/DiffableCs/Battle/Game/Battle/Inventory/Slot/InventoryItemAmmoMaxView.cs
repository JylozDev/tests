namespace Game.Battle.Inventory.Slot;

public class InventoryItemAmmoMaxView : MonoBehaviour, IItemSelectedView
{
	private static readonly StringBuilder _stringBuilder; //Field offset: 0x0
	[SerializeField]
	private TextMeshProUGUI _ammoTmp; //Field offset: 0x20
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x28
	private int _ammoCountValue; //Field offset: 0x30
	private int _ammoCountMaxValue; //Field offset: 0x34
	private Nullable<Boolean> _isShow; //Field offset: 0x38
	private Nullable<Int32> _renderedAmmoCount; //Field offset: 0x3C
	private Nullable<Int32> _renderedAmmoCountMax; //Field offset: 0x44
	private string _renderedAmmoColor; //Field offset: 0x50
	private string _renderedAmmoMaxColor; //Field offset: 0x58

	private static InventoryItemAmmoMaxView() { }

	public InventoryItemAmmoMaxView() { }

	public void Hide() { }

	public void SetAmmoCount(int currentAmmo, int maxAmmo) { }

	public override void SetSelected(bool value) { }

	private void UpdateColorsAndEnabled() { }

}

