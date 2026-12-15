namespace Game.Battle.Entities.Player.ProlongedActions;

public class ReviveCharacterProlongedAction : IProlongedAction, IInterruptAction
{
	private readonly ProlongedInteractionModel _model; //Field offset: 0x10
	private int _entityId; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x20

	public override long Duration
	{
		 get { } //Length: 6
	}

	public override long EndTs
	{
		 get { } //Length: 29
	}

	public override bool IsActive
	{
		 get { } //Length: 11
	}

	public override bool IsShowAim
	{
		 get { } //Length: 3
	}

	public override LocalizedString Label
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool UsePredictExtraTime
	{
		 get { } //Length: 3
	}

	public ReviveCharacterProlongedAction(ProlongedInteractionModel model, LocalizedString label) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	public override bool get_IsShowAim() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

	public override bool get_UsePredictExtraTime() { }

	public override void Interrupt(BattleInputModel battleInputModel) { }

	public override void UpdateInterruptData() { }

}

