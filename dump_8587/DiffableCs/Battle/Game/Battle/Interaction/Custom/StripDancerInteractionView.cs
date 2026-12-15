namespace Game.Battle.Interaction.Custom;

public class StripDancerInteractionView : CustomInteractionView
{
	[CompilerGenerated]
	[SerializeField]
	private Animator <Animator>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private AnimationStateAssistant <Assistant>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Event <Sound>k__BackingField; //Field offset: 0x60
	private readonly int _trigger; //Field offset: 0x68

	public private Animator Animator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationStateAssistant Assistant
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual bool HideOnCooldown
	{
		 get { } //Length: 3
	}

	public virtual bool IsBusy
	{
		 get { } //Length: 35
	}

	public private Event Sound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StripDancerInteractionView() { }

	public virtual void CustomAction() { }

	[CompilerGenerated]
	public Animator get_Animator() { }

	[CompilerGenerated]
	public AnimationStateAssistant get_Assistant() { }

	public virtual bool get_HideOnCooldown() { }

	public virtual bool get_IsBusy() { }

	[CompilerGenerated]
	public Event get_Sound() { }

	[CompilerGenerated]
	private void set_Animator(Animator value) { }

	[CompilerGenerated]
	private void set_Assistant(AnimationStateAssistant value) { }

	[CompilerGenerated]
	private void set_Sound(Event value) { }

}

