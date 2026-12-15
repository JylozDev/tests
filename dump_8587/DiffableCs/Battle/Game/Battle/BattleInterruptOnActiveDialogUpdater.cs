namespace Game.Battle;

public class BattleInterruptOnActiveDialogUpdater : IUpdater
{
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18

	public BattleInterruptOnActiveDialogUpdater(BattleInputModel battleInputModel, ProlongedActionProcessModel prolongedActionProcessModel) { }

	public override void Update() { }

}

