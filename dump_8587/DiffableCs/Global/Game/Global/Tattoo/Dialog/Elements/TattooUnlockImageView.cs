namespace Game.Global.Tattoo.Dialog.Elements;

public class TattooUnlockImageView : MonoBehaviour
{
	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32, Int32> _text; //Field offset: 0x28

	public TattooUnlockImageView() { }

	public void SetGrade(int current, int max) { }

	public void SetIcon(Sprite sprite) { }

}

