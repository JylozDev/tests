namespace Game.Global.UI.Tooltip;

public class ItemStatView : MonoBehaviour
{
	private enum Item : int
	{
		Description = 0,
		Stat = 1,
	}

	[SerializeField]
	private TextMeshProUGUI _statName; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _statValue; //Field offset: 0x28
	[SerializeField]
	private GraphicsPalette _statPalette; //Field offset: 0x30
	[SerializeField]
	private ColorStyleViewDescription _colorStyle; //Field offset: 0x38
	[EnumInfo(typeof(Item))]
	[SerializeField]
	private EnumStateElement<Item> _state; //Field offset: 0x40

	public ItemStatView() { }

	public void SetStatName(string statName) { }

	public void SetStatValue(string statValue, bool isEnabled) { }

}

