namespace Game.Global.Tutorial;

public class TutorialModel
{
	[CompilerGenerated]
	private TutorialStepDescription <Step>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Int32> <SubStep>k__BackingField; //Field offset: 0x18

	public bool IsFinished
	{
		 get { } //Length: 11
	}

	public private TutorialStepDescription Step
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Nullable<Int32> SubStep
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TutorialModel() { }

	public bool get_IsFinished() { }

	[CompilerGenerated]
	public TutorialStepDescription get_Step() { }

	[CompilerGenerated]
	public Nullable<Int32> get_SubStep() { }

	public bool IsActiveStep(TutorialStepDescription step) { }

	public bool IsActiveStep(TutorialStepDescription step, int subStep) { }

	public bool IsStepCompleted(TutorialStepDescription step) { }

	public void ResetSubStep() { }

	[CompilerGenerated]
	private void set_Step(TutorialStepDescription value) { }

	[CompilerGenerated]
	private void set_SubStep(Nullable<Int32> value) { }

	public void SetStep(TutorialStepDescription step) { }

	public void SetSubStep(int subStep) { }

}

