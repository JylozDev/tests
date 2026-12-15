namespace Game.Battle.VendorTree;

public class VendorTreeDirtyCashCountModelUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly DirtyCashModel _dirtyCashModel; //Field offset: 0x20
	private readonly CharacterLaunderingModel _characterLaundering; //Field offset: 0x28
	private readonly VipModel _vipModel; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x38
	private bool _isUnlockAvailable; //Field offset: 0x40

	public VendorTreeDirtyCashCountModelUpdater(BattleModel battleModel, DirtyCashModel dirtyCashModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	public override void Update() { }

	private void UpdateAmount() { }

	private void UpdateLaundering() { }

}

