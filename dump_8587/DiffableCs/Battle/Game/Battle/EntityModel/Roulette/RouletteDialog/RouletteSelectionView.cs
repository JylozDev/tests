namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteSelectionView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Animator <ButtonAnimation>k__BackingField; //Field offset: 0x28
	private Nullable<Boolean> _selected; //Field offset: 0x30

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

	public RouletteSelectionView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	private Animator get_ButtonAnimation() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonAnimation(Animator value) { }

	public void SetSelected(bool value) { }

}

