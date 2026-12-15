namespace Game.Global.UI.Tooltip;

public class TooltipCarUpgradeView : MonoBehaviour
{
	[SerializeField]
	private CarUpgradeColorStyleViewDescription _colorStyle; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _changedParamText; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _powerText; //Field offset: 0x30
	[SerializeField]
	private List<Image> _paramRareList; //Field offset: 0x38

	public TooltipCarUpgradeView() { }

	public void Hide() { }

	public void Show(CarUpgradeViewStatsModel mode) { }

}

