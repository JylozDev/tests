namespace Game.Global.Inventory.Reveal.Views;

[ExecuteAlways]
public class InventoryItemCellShineFxView : MonoBehaviour
{
	private static readonly int _shineColorId; //Field offset: 0x0
	private static readonly int _shineTextureId; //Field offset: 0x4
	private static readonly int _progressId; //Field offset: 0x8
	private static readonly int _angleId; //Field offset: 0xC
	private static readonly int _widthId; //Field offset: 0x10
	private static readonly int _softnessId; //Field offset: 0x14
	private static readonly int _intensityId; //Field offset: 0x18
	private static readonly int _rectId; //Field offset: 0x1C
	private static readonly int _srcBlendId; //Field offset: 0x20
	private static readonly int _dstBlendId; //Field offset: 0x24
	private static readonly int _srcAlphaBlendId; //Field offset: 0x28
	private static readonly int _dstAlphaBlendId; //Field offset: 0x2C
	[SerializeField]
	private Image _image; //Field offset: 0x20
	private RevealShineFxSettings _settings; //Field offset: 0x28
	private Material _materialInstance; //Field offset: 0x60
	private readonly Vector3[] _worldCorners; //Field offset: 0x68

	private static InventoryItemCellShineFxView() { }

	public InventoryItemCellShineFxView() { }

	private void ApplyBlendMode() { }

	private void ApplyMaterialProperties() { }

	private void ApplyRect() { }

	public void ApplySettings(RevealShineFxSettings settings, Material materialTemplate) { }

	private void ApplyShineTexture() { }

	public void DisableImage() { }

	public void EnableImage() { }

	private void EnsureMaterialInstance(Material material) { }

	private Rect GetCanvasSpaceRect(RectTransform rectTransform) { }

	private void OnDestroy() { }

	private void ReleaseMaterialInstance() { }

	private void SetBlendMode(BlendMode srcBlend, BlendMode dstBlend, BlendMode srcAlphaBlend, BlendMode dstAlphaBlend) { }

	private void SetBlendModeProperty(int propertyId, BlendMode blendMode) { }

	private void SetMaterialDirty() { }

	public void SetProgress(float progress) { }

}

