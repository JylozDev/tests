namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterGenderToggleSwitchView : SkinCenterContainerView
{
	internal enum SwipeState : int
	{
		ToMale = 0,
		ToFemale = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Button>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private StateAnimation <Animation>k__BackingField; //Field offset: 0x40

	public private StateAnimation Animation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterGenderToggleSwitchView() { }

	[CompilerGenerated]
	public StateAnimation get_Animation() { }

	[CompilerGenerated]
	public ClickButtonView get_Button() { }

	[CompilerGenerated]
	private void set_Animation(StateAnimation value) { }

	[CompilerGenerated]
	private void set_Button(ClickButtonView value) { }

}

