namespace Game.Battle.Entities.Player.ProlongedActions;

public class UsePointOfInterestProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x20

	public override long Duration
	{
		 get { } //Length: 185
	}

	public override long EndTs
	{
		 get { } //Length: 29
	}

	public override bool IsActive
	{
		 get { } //Length: 95
	}

	public override LocalizedString Label
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UsePointOfInterestProlongedAction(ProlongedInteractionModel model, LocalizedString label, WorldEntitiesModel worldEntitiesModel) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

	private long GetUseTime(int entityId) { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

}

