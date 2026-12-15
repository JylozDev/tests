namespace Game.Global.Codex.Views;

public class CodexPageElementView : MonoBehaviour
{
	private IText _currentTitle; //Field offset: 0x20
	[SerializeField]
	private StateElementBase _activeNotify; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Animator <ButtonAnimation>k__BackingField; //Field offset: 0x40
	private Nullable<Boolean> _selected; //Field offset: 0x48

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private Animator ButtonAnimation
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexPageElementView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	private Animator get_ButtonAnimation() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonAnimation(Animator value) { }

	public void SetNotify(bool notify) { }

	public void SetSelected(bool value) { }

	public void SetTitle(IText title) { }

}

