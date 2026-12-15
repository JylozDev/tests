namespace Game.Battle.Inventory;

public class CloseDialogOnCopRoleChangedUpdater : IUpdater
{
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x10
	private readonly IScreenModel _screenModel; //Field offset: 0x18

	public CloseDialogOnCopRoleChangedUpdater(BattleCharacterModel characterModel, IScreenModel screenModel) { }

	public override void Update() { }

}

