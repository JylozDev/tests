namespace Game.Battle.Entities.Player.ProlongedActions;

public class SetHandcuffToTargetProlongedAction : IProlongedAction
{
	private readonly ArrestTargetModel _model; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocalizedString <Label>k__BackingField; //Field offset: 0x18

	public override long Duration
	{
		 get { } //Length: 77
	}

	public override long EndTs
	{
		 get { } //Length: 29
	}

	public override bool IsActive
	{
		 get { } //Length: 29
	}

	public override LocalizedString Label
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetHandcuffToTargetProlongedAction(ArrestTargetModel model, LocalizedString label) { }

	public override long get_Duration() { }

	public override long get_EndTs() { }

	public override bool get_IsActive() { }

	[CompilerGenerated]
	public override LocalizedString get_Label() { }

}

