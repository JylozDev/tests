namespace Game.Battle.EntityModel.Plot;

public class LaptopTargetActions : IPlotInteractiveActions
{
	private readonly LocalizedString _name; //Field offset: 0x10
	private readonly LaptopViewDescriptions _laptopViewDescriptions; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly LaptopDialogModel _laptopDialogModel; //Field offset: 0x30
	private readonly TraderInventoryModel _traderInventoryModel; //Field offset: 0x38
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x40
	private readonly DialogType _type; //Field offset: 0x48
	[CompilerGenerated]
	private readonly TargetAction <UseAction>k__BackingField; //Field offset: 0x50

	public override TargetAction UseAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LaptopTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleNpcModel battleNpcModel, BattleScreenContent battleScreenContent, LocalizedString tip, DialogType type) { }

	[CompilerGenerated]
	private void <OpenLaptopDialog>g__ShowDialog|13_0() { }

	[CompilerGenerated]
	public override TargetAction get_UseAction() { }

	private void OpenLaptopDialog() { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = 0) { }

}

