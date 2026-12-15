namespace Game.Battle.Entities.Player.ProlongedActions;

public class UnlockProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly DeferredOpenModel _deferredOpenModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly LocalizedString _searchLabel; //Field offset: 0x28
	private readonly LocalizedString _unlockLabel; //Field offset: 0x30
	private int _entityId; //Field offset: 0x38

	public override long Duration
	{
		 get { } //Length: 48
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
		 get { } //Length: 1003
	}

	public override bool UsePredictExtraTime
	{
		 get { } //Length: 3
	}

	public UnlockProlongedAction(ProlongedInteractionModel model, DeferredOpenModel deferredOpenModel, IBattleEntitiesModel battleEntitiesModel, LocalizedString searchLabel, LocalizedString unlockLabel) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	public override LocalizedString get_Label() { }

	public override bool get_UsePredictExtraTime() { }

	private long GetUnlockDuration(int entityId) { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

	public override void UpdateInterruptData() { }

}

