namespace Game.Global.SkinCenter.Customization.Views;

public class CustomizeCharacterAnimationView : MonoBehaviour
{
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	private AnimatorOverrideController _controller; //Field offset: 0x28
	private bool _isInited; //Field offset: 0x30

	public private AnimatorOverrideController Controller
	{
		 get { } //Length: 105
		private set { } //Length: 13
	}

	public CustomizeCharacterAnimationView() { }

	private void Awake() { }

	public AnimatorOverrideController get_Controller() { }

	private void Init() { }

	private void OnDestroy() { }

	public void PlayAction(int index) { }

	public void PlayEmotion(int index) { }

	public void ResetActionTrigger() { }

	private void set_Controller(AnimatorOverrideController value) { }

}

