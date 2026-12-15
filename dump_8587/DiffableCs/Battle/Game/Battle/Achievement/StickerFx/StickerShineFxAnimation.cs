namespace Game.Battle.Achievement.StickerFx;

public class StickerShineFxAnimation : MonoBehaviour
{
	[SerializeField]
	private InventoryItemCellShineFxView _view; //Field offset: 0x20
	[SerializeField]
	private Material _material; //Field offset: 0x28
	[SerializeField]
	private RevealShineFxSettings _settings; //Field offset: 0x30
	[SerializeField]
	private float _progress; //Field offset: 0x68
	private bool _isShining; //Field offset: 0x6C

	public StickerShineFxAnimation() { }

	private void OnDidApplyAnimationProperties() { }

}

