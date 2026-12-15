namespace Game.Screens.MainLogoScreen;

public class LogoScreenView : MonoBehaviour
{
	private static readonly int _logoAnimationHash; //Field offset: 0x0
	[SerializeField]
	private Animator _logoAnimation; //Field offset: 0x20
	[SerializeField]
	private AnimatorEventView _animationEventView; //Field offset: 0x28
	[SerializeField]
	private Event _eventView; //Field offset: 0x30
	private TaskCompletionSource<Unit> _logoAnimationTask; //Field offset: 0x38
	private GameObject _soundEmitter; //Field offset: 0x40
	private bool _wasHide; //Field offset: 0x48

	private static LogoScreenView() { }

	public LogoScreenView() { }

	private void Awake() { }

	public void Hide() { }

	public Task ShowLogo(GameObject soundEmitter) { }

	private void Update() { }

}

