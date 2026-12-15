namespace Game.Global.Settings;

public class SettingsTabsModel
{
	internal enum Tab : int
	{
		Graphic = 1,
		Sound = 2,
		Control = 3,
		Social = 4,
		Other = 5,
	}

	[CompilerGenerated]
	private readonly TabData<Tab> <CurrentTab>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasFocusedInputField>k__BackingField; //Field offset: 0x18

	public TabData<Tab> CurrentTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasFocusedInputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SettingsTabsModel() { }

	[CompilerGenerated]
	public TabData<Tab> get_CurrentTab() { }

	[CompilerGenerated]
	public bool get_HasFocusedInputField() { }

	[CompilerGenerated]
	public void set_HasFocusedInputField(bool value) { }

}

