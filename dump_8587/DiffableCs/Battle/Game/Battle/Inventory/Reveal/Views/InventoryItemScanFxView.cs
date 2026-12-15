namespace Game.Battle.Inventory.Reveal.Views;

[ExecuteAlways]
public class InventoryItemScanFxView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _root; //Field offset: 0x20
	[SerializeField]
	private ProceduralFrame _scanFrame; //Field offset: 0x28
	[SerializeField]
	private AnimationCurve _progressCurve; //Field offset: 0x30

	public InventoryItemScanFxView() { }

	public void SetProgress(float progress) { }

	public void SetSize(Vector2 size) { }

}

