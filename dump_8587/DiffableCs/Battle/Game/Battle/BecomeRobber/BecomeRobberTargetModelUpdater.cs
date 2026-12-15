namespace Game.Battle.BecomeRobber;

public class BecomeRobberTargetModelUpdater : IUpdater
{
	private readonly TargetModel _targetModel; //Field offset: 0x10
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x18
	private bool _isActive; //Field offset: 0x20

	public BecomeRobberTargetModelUpdater(TargetModel targetModel, BecomeRobberModel becomeRobberModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__3_0() { }

	public override void Update() { }

}

