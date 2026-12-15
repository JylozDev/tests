namespace Game.Global.Reputation;

public class ReputationButtonPointerViewUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly ReputationViewModel _reputationViewModel; //Field offset: 0x18
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x20
	private readonly ReputationDialogView _view; //Field offset: 0x28
	private Nullable<Boolean> _isActive; //Field offset: 0x30

	public ReputationButtonPointerViewUpdater(TutorialModel tutorialModel, ReputationViewModel reputationViewModel, SkinCenterModel skinCenterModel, ReputationDialogView view, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

