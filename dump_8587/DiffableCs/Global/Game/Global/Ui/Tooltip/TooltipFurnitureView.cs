namespace Game.Global.UI.Tooltip;

public class TooltipFurnitureView : MonoBehaviour
{
	[SerializeField]
	private GameObject _panel; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32> _cargoCount; //Field offset: 0x28
	[SerializeField]
	private TextLabel<Int32> _inventoryCellCount; //Field offset: 0x30
	[SerializeField]
	private GameObject _cargoContainer; //Field offset: 0x38
	[SerializeField]
	private GameObject _inventoryContainer; //Field offset: 0x40

	public TooltipFurnitureView() { }

	public void Hide() { }

	public void ShowStats(FurnitureTooltipData tooltipData) { }

	private void ShowStats(int cargo, int inventory) { }

}

