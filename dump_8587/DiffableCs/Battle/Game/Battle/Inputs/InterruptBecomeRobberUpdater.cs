namespace Game.Battle.Inputs;

public class InterruptBecomeRobberUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private readonly Action _reset; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x38

	public InterruptBecomeRobberUpdater(BattleModel battleModel, GlobalModel globalModel, ModalDialogModel modalDialogModel, Action reset, PartyModel partyModel) { }

	public override void Update() { }

}

