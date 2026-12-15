namespace TalkSystem.TalkSystem.Runtime.Contexts;

public class PlayerContextNode : RuntimeNode
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Phrase>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <IsReturnToPrevious>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <IsFinal>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[SerializeField]
	private List<String> <TutorialStepsToComplete>k__BackingField; //Field offset: 0x30

	public private bool IsFinal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsReturnToPrevious
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString Phrase
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<String> TutorialStepsToComplete
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlayerContextNode(LocalizedString phrase, bool isReturnToPrevious, bool isFinal, List<String> tutorialStepsToComplete) { }

	[CompilerGenerated]
	public bool get_IsFinal() { }

	[CompilerGenerated]
	public bool get_IsReturnToPrevious() { }

	[CompilerGenerated]
	public LocalizedString get_Phrase() { }

	[CompilerGenerated]
	public List<String> get_TutorialStepsToComplete() { }

	[CompilerGenerated]
	private void set_IsFinal(bool value) { }

	[CompilerGenerated]
	private void set_IsReturnToPrevious(bool value) { }

	[CompilerGenerated]
	private void set_Phrase(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TutorialStepsToComplete(List<String> value) { }

}

