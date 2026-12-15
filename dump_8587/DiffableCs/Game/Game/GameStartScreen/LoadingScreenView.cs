namespace Game.GameStartScreen;

public class LoadingScreenView : MonoBehaviour
{
	private const float DefaultStepDuration = 1; //Field offset: 0x0
	private const float OverdueFillRate = 0,1; //Field offset: 0x0
	[SerializeField]
	private GameObject _root; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _progress; //Field offset: 0x28
	[SerializeField]
	private Image _progressBar; //Field offset: 0x30
	[SerializeField]
	private GameObject _downloadingContentProgressRoot; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _downloadingProgressLabel; //Field offset: 0x40
	[SerializeField]
	private StateGroup _deviceState; //Field offset: 0x48
	[SerializeField]
	private Image _background; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LoadingTipPanelView <LoadingTipPanelView>k__BackingField; //Field offset: 0x58
	private float _targetFillAmount; //Field offset: 0x60
	private float _maxFillAmount; //Field offset: 0x64
	private float _fillSpeed; //Field offset: 0x68

	public private LoadingTipPanelView LoadingTipPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LoadingScreenView() { }

	private void Awake() { }

	private void Clear() { }

	[CompilerGenerated]
	public LoadingTipPanelView get_LoadingTipPanelView() { }

	[CompilerGenerated]
	private void set_LoadingTipPanelView(LoadingTipPanelView value) { }

	public void SetBackground(Sprite background) { }

	public void SetContentDownloadingProgressVisible(bool isVisible) { }

	public void SetDescription(LocalizedString text) { }

	public void SetDownloadingProgressText(string downloadingProgressDescription) { }

	public void SetProgress(int progressPercentage, int maxProgressPercentage, float expectedDuration) { }

	public void SetVisible(bool visible) { }

	private void Update() { }

}

