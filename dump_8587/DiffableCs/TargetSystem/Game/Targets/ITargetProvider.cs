namespace Game.Targets;

public interface ITargetProvider
{

	public List<ITargetAction> Actions
	{
		 get { } //Length: 0
	}

	public bool IsCashWithdrawalTargetProviderCrutch
	{
		 get { } //Length: 0
	}

	public bool IsUnlockContainerProviderCrutch
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
	}

	public List<ITargetAction> get_Actions() { }

	public bool get_IsCashWithdrawalTargetProviderCrutch() { }

	public bool get_IsUnlockContainerProviderCrutch() { }

	public int get_Priority() { }

	public void UpdateTarget() { }

}

