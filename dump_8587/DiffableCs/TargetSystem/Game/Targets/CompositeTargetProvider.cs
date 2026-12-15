namespace Game.Targets;

public class CompositeTargetProvider : ITargetProvider
{
	private readonly List<ITargetAction> _actions; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ITargetProvider> <Providers>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<ITargetAction> <Actions>k__BackingField; //Field offset: 0x20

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

	public List<ITargetProvider> Providers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal CompositeTargetProvider() { }

	[CompilerGenerated]
	public override List<ITargetAction> get_Actions() { }

	public override bool get_IsCashWithdrawalTargetProviderCrutch() { }

	public override bool get_IsUnlockContainerProviderCrutch() { }

	public override int get_Priority() { }

	[CompilerGenerated]
	public List<ITargetProvider> get_Providers() { }

	public override void UpdateTarget() { }

}

