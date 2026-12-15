namespace Game.Battle.Target;

public abstract class TargetActionsProvider : ITargetProvider
{
	private readonly List<ITargetAction> _actions; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ITargetAction> <Actions>k__BackingField; //Field offset: 0x18

	public override List<ITargetAction> Actions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsCashWithdrawalTargetProviderCrutch
	{
		 get { } //Length: 3
	}

	public override bool IsUnlockContainerProviderCrutch
	{
		 get { } //Length: 3
	}

	public override int Priority
	{
		 get { } //Length: 11
	}

	protected TargetActionsProvider() { }

	protected private abstract void FillTargetActions(List<ITargetAction> actions) { }

	private override void Game.Targets.ITargetProvider.UpdateTarget() { }

	[CompilerGenerated]
	public override List<ITargetAction> get_Actions() { }

	public override bool get_IsCashWithdrawalTargetProviderCrutch() { }

	public override bool get_IsUnlockContainerProviderCrutch() { }

	public override int get_Priority() { }

}

