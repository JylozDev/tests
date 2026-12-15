namespace Game.Battle.Achievement.StickerFx;

[ExecuteAlways]
public class StickerSilhouetteFxView : MonoBehaviour
{
	private static readonly int _revealColorId; //Field offset: 0x0
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeField]
	private Material _material; //Field offset: 0x28
	[SerializeField]
	private Color _hoveredColor; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _hoverWeight; //Field offset: 0x40
	private Material _materialInstance; //Field offset: 0x48

	private static StickerSilhouetteFxView() { }

	public StickerSilhouetteFxView() { }

	private void ApplyWeight() { }

	private void EnsureMaterialInstance() { }

	private void OnDestroy() { }

	private void OnDidApplyAnimationProperties() { }

	private void ReleaseMaterialInstance() { }

}

