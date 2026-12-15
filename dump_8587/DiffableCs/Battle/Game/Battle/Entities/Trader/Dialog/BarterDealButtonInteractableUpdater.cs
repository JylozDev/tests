namespace Game.Battle.Entities.Trader.Dialog;

public class BarterDealButtonInteractableUpdater : IUpdater
{
	private readonly CompositeButtonView _makeADealButton; //Field offset: 0x10
	private readonly BarterDialogModel _barterDialog; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20

	public BarterDealButtonInteractableUpdater(CompositeButtonView makeADealButton, BarterDialogModel barterDialog, BattleModel battleModel) { }

	public override void Update() { }

}

