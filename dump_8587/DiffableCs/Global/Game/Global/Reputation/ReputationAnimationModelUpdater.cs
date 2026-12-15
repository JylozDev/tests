namespace Game.Global.Reputation;

public class ReputationAnimationModelUpdater : IUpdater
{
	private const int _animationCooldown = 20; //Field offset: 0x0
	private static readonly Int32[] _animationActionIndexes; //Field offset: 0x0
	private readonly ReputationDialogModel _dialogModel; //Field offset: 0x10
	private readonly ReputationViewModel _viewModel; //Field offset: 0x18
	private readonly AnimationModel _animationModel; //Field offset: 0x20

	private static ReputationAnimationModelUpdater() { }

	public ReputationAnimationModelUpdater(ReputationDialogModel dialogModel, ReputationViewModel viewModel) { }

	public override void Update() { }

}

