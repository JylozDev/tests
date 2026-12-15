namespace Game.Shared.Models;

public class GlobalUISoundModel
{
	internal enum TutorialState : int
	{
		None = 0,
		TutorialNew = 1,
		TutorialCompleted = 2,
	}

	[CompilerGenerated]
	private TutorialState <TutorialType>k__BackingField; //Field offset: 0x10
	private readonly Dictionary<GlobalUISoundType, Event> _sounds; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<GlobalUISoundType, Event> <ActiveSounds>k__BackingField; //Field offset: 0x20

	public Dictionary<GlobalUISoundType, Event> ActiveSounds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private TutorialState TutorialType
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public GlobalUISoundModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public Dictionary<GlobalUISoundType, Event> get_ActiveSounds() { }

	[CompilerGenerated]
	public TutorialState get_TutorialType() { }

	public Event GetSoundEvent(GlobalUISoundType uiSoundType) { }

	public void PlaySound(GlobalUISoundType uiSoundType) { }

	public void PlayTutorial(TutorialState state) { }

	[CompilerGenerated]
	private void set_TutorialType(TutorialState value) { }

	public void SetSound(GlobalUISoundType uiSoundType, Event soundEvent) { }

}

