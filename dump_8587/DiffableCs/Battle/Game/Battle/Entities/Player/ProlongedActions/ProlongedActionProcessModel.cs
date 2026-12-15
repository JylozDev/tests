namespace Game.Battle.Entities.Player.ProlongedActions;

public class ProlongedActionProcessModel
{
	[CompilerGenerated]
	private IProlongedAction <Action>k__BackingField; //Field offset: 0x10

	public IProlongedAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsActive
	{
		 get { } //Length: 73
	}

	public ProlongedActionProcessModel() { }

	[CompilerGenerated]
	public IProlongedAction get_Action() { }

	public bool get_IsActive() { }

	[CompilerGenerated]
	public void set_Action(IProlongedAction value) { }

	public bool TryGetInterruptAction(out IInterruptAction action) { }

}

