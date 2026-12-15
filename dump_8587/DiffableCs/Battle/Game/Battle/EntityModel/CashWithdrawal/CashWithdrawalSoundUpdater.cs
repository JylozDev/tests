namespace Game.Battle.EntityModel.CashWithdrawal;

public class CashWithdrawalSoundUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private CashWithdrawalViewDescriptions _cashWithdrawalViewDescriptions; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private Transform _soundEntityTransform; //Field offset: 0x30
	private BattleUISoundModel _battleUISoundModel; //Field offset: 0x38
	private CashWithdrawalClientModel _clientModel; //Field offset: 0x40
	private CashWithdrawalEventModel _confirmEventModel; //Field offset: 0x48
	private bool _lastValueConfirm; //Field offset: 0x50
	private State _lastState; //Field offset: 0x54

	public CashWithdrawalSoundUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public CashWithdrawalSoundUpdater Init(CashWithdrawalViewDescriptions cashWithdrawalViewDescriptions, SoundEmitter soundEmitter, Transform soundEntityTransform, BattleUISoundModel battleUISoundModel, CashWithdrawalClientModel clientModel, CashWithdrawalEventModel confirmEventModel) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateSound2D() { }

	private void UpdateSound3D() { }

	private void UpdateState() { }

}

