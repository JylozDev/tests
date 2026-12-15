namespace Game.Targets;

public class TargetModel
{
	private int _enableCounter; //Field offset: 0x10
	private bool _hasTarget; //Field offset: 0x14
	private ITargetProvider _targetProvider; //Field offset: 0x18
	private ITargetObject _targetObject; //Field offset: 0x20
	[CompilerGenerated]
	private bool <MoreThenOneActions>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <CurrentAction>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <CurrentActionItem>k__BackingField; //Field offset: 0x30

	public private int CurrentAction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int CurrentActionItem
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsEnabled
	{
		 get { } //Length: 8
	}

	public private bool MoreThenOneActions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TargetModel(int enableCounter = 1) { }

	public void Clear() { }

	public void Disable() { }

	public void Enable() { }

	[CompilerGenerated]
	public int get_CurrentAction() { }

	[CompilerGenerated]
	public int get_CurrentActionItem() { }

	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public bool get_MoreThenOneActions() { }

	public int GetGlobalActionIndex() { }

	public bool HasTarget() { }

	public void NextActionItem() { }

	public void PrevActionItem() { }

	[CompilerGenerated]
	private void set_CurrentAction(int value) { }

	[CompilerGenerated]
	private void set_CurrentActionItem(int value) { }

	[CompilerGenerated]
	private void set_MoreThenOneActions(bool value) { }

	public void SetActionByGlobalIndex(int globalIndex) { }

	public void SetTarget(bool hasTarget, ITargetObject targetObject, ITargetProvider targetProvider) { }

	public bool TryGetTarget(out ITargetObject targetObject, out ITargetProvider targetProvider) { }

}

