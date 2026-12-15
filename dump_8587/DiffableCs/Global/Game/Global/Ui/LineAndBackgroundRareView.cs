namespace Game.Global.UI;

public class LineAndBackgroundRareView : MonoBehaviour, IItemRareView
{
	[SerializeField]
	private GraphicsPalette _rarityLinePalette; //Field offset: 0x20
	[SerializeField]
	private GraphicsPalette _rarityBackgroundPalette; //Field offset: 0x28
	[SerializeField]
	private RareSpritesViewDescriptions _rareSpritesViewDescriptions; //Field offset: 0x30

	public LineAndBackgroundRareView() { }

	public override void SetRarity(RarityItem rareItem) { }

}

