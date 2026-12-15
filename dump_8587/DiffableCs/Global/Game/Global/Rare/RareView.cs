namespace Game.Global.Rare;

public class RareView
{
	[SerializeField]
	private RareColorsViewDescription _rareColors; //Field offset: 0x10
	[SerializeField]
	private GraphicsPalette _graphicsPalette; //Field offset: 0x18
	[Range(0, 1)]
	[SerializeField]
	private float _alpha; //Field offset: 0x20
	[SerializeField]
	private bool _overrideRarityHeight; //Field offset: 0x24
	private RectTransform _rect; //Field offset: 0x28
	private RarityItem _lastRarity; //Field offset: 0x30

	public RareView() { }

	public void SetRarity(RarityItem rarity) { }

}

