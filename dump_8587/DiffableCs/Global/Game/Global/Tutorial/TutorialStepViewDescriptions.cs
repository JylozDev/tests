namespace Game.Global.Tutorial;

public class TutorialStepViewDescriptions : ViewDescriptions<TutorialStepDescription, TutorialStepViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Sprite <TutorialIcon>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Sprite <DebtIcon>k__BackingField; //Field offset: 0x30

	public Sprite DebtIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Sprite TutorialIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TutorialStepViewDescriptions() { }

	[CompilerGenerated]
	public Sprite get_DebtIcon() { }

	[CompilerGenerated]
	public Sprite get_TutorialIcon() { }

	[CompilerGenerated]
	public void set_DebtIcon(Sprite value) { }

	[CompilerGenerated]
	public void set_TutorialIcon(Sprite value) { }

	public bool TryGetStepDescription(TutorialStepDescription step, out TutorialStepViewDescription stepDescription) { }

}

