namespace Game.Global.Tattoo.Dialog.Elements;

public class TattooUnlockProgressView : MonoBehaviour
{
	[SerializeField]
	private Image _circleImage; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32, Int32> _progressText; //Field offset: 0x28

	public TattooUnlockProgressView() { }

	public void SetProgress(int current, int max) { }

}

