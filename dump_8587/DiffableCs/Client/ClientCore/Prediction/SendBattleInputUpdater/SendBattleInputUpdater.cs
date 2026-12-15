namespace ClientCore.Prediction.SendBattleInputUpdater;

public class SendBattleInputUpdater : ISendBattleInputUpdater
{
	private const int _inputsPerMessage = 2; //Field offset: 0x0
	private readonly IBattleInputDataModel _battleInputDataModel; //Field offset: 0x10
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x18
	private readonly AckSnapshotsModel _ackSnapshotsModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly Action<IMessage> _unreliableSend; //Field offset: 0x30
	private long _lastTickIndex; //Field offset: 0x38
	private long _lastSentInputIndex; //Field offset: 0x40
	private readonly IBattleInputCache _inputsCache; //Field offset: 0x48
	private readonly BattleInputMessage _battleInputMessage; //Field offset: 0x50

	public SendBattleInputUpdater(IBattleInputDataModel battleInputDataModel, IDataTickModel dataTickModel, AckSnapshotsModel ackSnapshotsModel, TimeModel time, Action<IMessage> unreliableSend) { }

	private void SendInput() { }

	public override void Update() { }

}

