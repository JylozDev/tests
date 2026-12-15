namespace Game.Battle.Entities.Building;

public class CloseDialogOnRespawnUpdater : IUpdater
{
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x10
	private readonly IScreenModel _screenModel; //Field offset: 0x18

	public CloseDialogOnRespawnUpdater(BattleCharacterModel characterModel, IScreenModel screenModel) { }

	public override void Update() { }

}

