namespace Game.Global.UI.Tooltip;

[CreateAssetMenu(fileName = "CarUpgradeColorStyleViewDescription", menuName = "ScriptableObjects/ColorStyles/CarUpgradeColorStyleViewDescription")]
public class CarUpgradeColorStyleViewDescription : ScriptableObject
{
	[SerializeField]
	public PaletteColor _commonColor; //Field offset: 0x18
	[SerializeField]
	public PaletteColor _rareColor; //Field offset: 0x20

	public CarUpgradeColorStyleViewDescription() { }

	public Color GetColorByRarityIndex(int rarity) { }

}

