namespace Game.Battle.Entities.Player.ProlongedActions;

public class CollectChargedCargoRewardProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly CargoChargeWorkbenchViewDescriptions _cargoChargeWorkbenchViewDescriptions; //Field offset: 0x20

	public override long Duration
	{
		 get { } //Length: 181
	}

	public override long EndTs
	{
		 get { } //Length: 29
	}

	public override bool IsActive
	{
		 get { } //Length: 11
	}

	public override LocalizedString Label
	{
		 get { } //Length: 199
	}

	public CollectChargedCargoRewardProlongedAction(ProlongedInteractionModel model, WorldEntitiesModel worldEntitiesModel, CargoChargeWorkbenchViewDescriptions cargoChargeWorkbenchViewDescriptions) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	public override LocalizedString get_Label() { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

}

