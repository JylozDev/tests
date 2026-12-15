namespace Game.Realm.Map.InfoPanel.Model;

public class InfoPanelDialogModel : ScreenModel
{
	[CompilerGenerated]
	private readonly TooltipMarginModel <Margin>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Rect <Rect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TabData<SoloModeTab> <CurrentSoloTab>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LocalizedString <EnterNotification>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <IsPartyEnterPressed>k__BackingField; //Field offset: 0x40

	public TabData<SoloModeTab> CurrentSoloTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocalizedString EnterNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Boolean> IsPartyEnterPressed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TooltipMarginModel Margin
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Rect Rect
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public InfoPanelDialogModel() { }

	[CompilerGenerated]
	public TabData<SoloModeTab> get_CurrentSoloTab() { }

	[CompilerGenerated]
	public LocalizedString get_EnterNotification() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsPartyEnterPressed() { }

	[CompilerGenerated]
	public TooltipMarginModel get_Margin() { }

	[CompilerGenerated]
	public Rect get_Rect() { }

	[CompilerGenerated]
	public void set_EnterNotification(LocalizedString value) { }

	[CompilerGenerated]
	public void set_IsPartyEnterPressed(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Rect(Rect value) { }

}

