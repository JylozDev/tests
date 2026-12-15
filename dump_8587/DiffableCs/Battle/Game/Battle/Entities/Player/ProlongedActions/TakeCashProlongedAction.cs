namespace Game.Battle.Entities.Player.ProlongedActions;

public class TakeCashProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x28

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
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TakeCashProlongedAction(ProlongedInteractionModel model, LocalizedString label, IBattleEntitiesModel battleEntitiesModel) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

	private long GetDuration(int entityId) { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

}

