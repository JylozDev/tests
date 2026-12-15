namespace Game.Battle.Inventory.Reveal.Views;

[ExecuteAlways]
public class InventoryItemIconRevealFxView : MonoBehaviour
{
	private static readonly int _revealColorId; //Field offset: 0x0
	private static readonly int _glowColorId; //Field offset: 0x4
	private static readonly int _progressId; //Field offset: 0x8
	private static readonly int _glowIntensityId; //Field offset: 0xC
	private static readonly int _glowPowerId; //Field offset: 0x10
	[SerializeField]
	private Image _iconImage; //Field offset: 0x20
	private IconRevealFxSettings _settings; //Field offset: 0x28
	private Material _materialInstance; //Field offset: 0x50

	private static InventoryItemIconRevealFxView() { }

	public InventoryItemIconRevealFxView() { }

	private void ApplyMaterialProperties() { }

	public void ApplySettings(IconRevealFxSettings settings, Material materialTemplate) { }

	public void DisableIconShine() { }

	public void EnableIconShine(Sprite sprite, PaletteColor color) { }

	private void EnsureMaterialInstance(Material material) { }

	private void OnDestroy() { }

	private void ReleaseMaterialInstance() { }

	public void SetProgress(float progress) { }

}

