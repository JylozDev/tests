namespace Game.Battle.Ui;

public abstract class BecomeRobberPanelView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private BecomeRobberPanelHighlightView <BecomeRobberPanelHighlightView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Image _progressImage; //Field offset: 0x28
	[SerializeField]
	private GameObject EffectButtonContainer; //Field offset: 0x30
	[SerializeField]
	private Animation EffectButton; //Field offset: 0x38
	private Nullable<Boolean> _isAnimationActive; //Field offset: 0x40

	public private BecomeRobberPanelHighlightView BecomeRobberPanelHighlightView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected BecomeRobberPanelView() { }

	private void Awake() { }

	[CompilerGenerated]
	public BecomeRobberPanelHighlightView get_BecomeRobberPanelHighlightView() { }

	[CompilerGenerated]
	private void set_BecomeRobberPanelHighlightView(BecomeRobberPanelHighlightView value) { }

	public void SetProgress(float progress) { }

	public void SetVisibleEffectButton(bool value) { }

}

