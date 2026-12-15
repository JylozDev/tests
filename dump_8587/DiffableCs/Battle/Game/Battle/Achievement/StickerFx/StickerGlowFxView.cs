namespace Game.Battle.Achievement.StickerFx;

[ExecuteAlways]
public class StickerGlowFxView : MonoBehaviour
{
	private static readonly int _glowColorId; //Field offset: 0x0
	private static readonly int _outlineWidthId; //Field offset: 0x4
	private static readonly int _glowRadiusId; //Field offset: 0x8
	private static readonly int _glowFalloffId; //Field offset: 0xC
	private static readonly int _glowIntensityId; //Field offset: 0x10
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeField]
	private Material _material; //Field offset: 0x28
	[SerializeField]
	private StickerGlowState _hidden; //Field offset: 0x30
	[SerializeField]
	private StickerGlowState _hovered; //Field offset: 0x48
	[SerializeField]
	private StickerGlowState _pressed; //Field offset: 0x60
	[Range(0, 1)]
	[SerializeField]
	private float _hoverWeight; //Field offset: 0x78
	[Range(0, 1)]
	[SerializeField]
	private float _pressWeight; //Field offset: 0x7C
	private Material _materialInstance; //Field offset: 0x80

	private static StickerGlowFxView() { }

	public StickerGlowFxView() { }

	private void ApplyWeights() { }

	private float Blend(float hidden, float hovered, float pressed) { }

	private void EnsureMaterialInstance() { }

	private void OnDestroy() { }

	private void OnDidApplyAnimationProperties() { }

	private void ReleaseMaterialInstance() { }

}

