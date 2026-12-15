namespace Game.Battle.Entities.Player.ProlongedActions;

public class HideInObjectProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private int _entityId; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x28

	public override long Duration
	{
		 get { } //Length: 219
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

	private LocationHideObjectDescription LocationHideObjectDescription
	{
		private get { } //Length: 135
	}

	public override bool UsePredictExtraTime
	{
		 get { } //Length: 3
	}

	public HideInObjectProlongedAction(ProlongedInteractionModel model, LocationDescription location, LocalizedString label) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

	private LocationHideObjectDescription get_LocationHideObjectDescription() { }

	public override bool get_UsePredictExtraTime() { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

	public override void UpdateInterruptData() { }

}

