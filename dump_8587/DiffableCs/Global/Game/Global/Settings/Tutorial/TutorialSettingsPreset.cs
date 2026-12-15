namespace Game.Global.Settings.Tutorial;

[CreateAssetMenu(fileName = "TutorialSettingsPreset", menuName = "ScriptableObjects/Settings/TutorialSettingsPreset")]
public class TutorialSettingsPreset : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private bool <ShowInfoHints>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <ShowPresentationDialogs>k__BackingField; //Field offset: 0x19

	public private bool ShowInfoHints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool ShowPresentationDialogs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TutorialSettingsPreset() { }

	[CompilerGenerated]
	public bool get_ShowInfoHints() { }

	[CompilerGenerated]
	public bool get_ShowPresentationDialogs() { }

	[CompilerGenerated]
	private void set_ShowInfoHints(bool value) { }

	[CompilerGenerated]
	private void set_ShowPresentationDialogs(bool value) { }

}

