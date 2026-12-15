namespace Game.Global.UI;

public class NewContentIndicatorView : MonoBehaviour
{
	private static readonly int _play; //Field offset: 0x0
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	[SerializeField]
	private StateGroup _countStateGroup; //Field offset: 0x28
	[SerializeField]
	private TMP_Text _countText; //Field offset: 0x30

	private static NewContentIndicatorView() { }

	public NewContentIndicatorView() { }

	public void Hide() { }

	public void PlayAnimation() { }

	public void SetCount(int count) { }

	public void Show() { }

}

