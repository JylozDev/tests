namespace Game.Battle.Entities.Player.ProlongedActions;

public class TakeCargoProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly IPrimitiveModel<LocationEventDescription> _eventModel; //Field offset: 0x28
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x30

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

	public TakeCargoProlongedAction(ProlongedInteractionModel model, WorldEntitiesModel worldEntitiesModel, INow now, LocalizedString label, IPrimitiveModel<LocationEventDescription> eventModel) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

	private long GetTakeTime(int entityId) { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

}

