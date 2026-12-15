namespace Game.Battle.SideMenu.Dialog.Updaters;

public class CloseSideMenuUpdater : IUpdater
{
	private readonly IScreenModel _sideMenuScreenModel; //Field offset: 0x10
	private bool _isAnotherDialogActive; //Field offset: 0x18
	private readonly List<IScreenModel> _dialogs; //Field offset: 0x20

	public CloseSideMenuUpdater(BattleModel battleModel, GlobalModel globalModel) { }

	private bool IsAnotherDialogActive() { }

	public override void Update() { }

}

