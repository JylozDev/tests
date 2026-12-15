namespace Game.Battle.UiUpdater;

public class SideMenuButtonsInteractionModelUpdater : IUpdater
{
	private readonly SideMenuDialogScreenModel _dialogModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public SideMenuButtonsInteractionModelUpdater(SideMenuDialogScreenModel dialogModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

