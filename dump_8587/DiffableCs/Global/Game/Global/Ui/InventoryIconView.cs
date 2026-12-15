namespace Game.Global.UI;

public class InventoryIconView : MonoBehaviour, IItemDurabilityView
{
	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _iconPalette; //Field offset: 0x28
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x30
	private Nullable<Boolean> _enabled; //Field offset: 0x38

	public InventoryIconView() { }

	public void Clear() { }

	public override void SetBroken(bool value) { }

	public void SetEmpty() { }

	public void SetIcon(Sprite sprite) { }

	public void SetLock() { }

	private void UpdateEnabled(bool value) { }

}

