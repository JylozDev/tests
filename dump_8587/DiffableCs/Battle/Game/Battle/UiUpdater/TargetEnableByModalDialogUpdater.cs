namespace Game.Battle.UiUpdater;

public class TargetEnableByModalDialogUpdater : IUpdater
{
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x10
	private readonly TargetModel _targetModel; //Field offset: 0x18
	private bool _isOpened; //Field offset: 0x20

	public TargetEnableByModalDialogUpdater(ModalDialogModel modalDialogModel, TargetModel targetModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__3_0() { }

	public override void Update() { }

}

