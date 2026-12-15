namespace ClientCore.AckSnapshots.SendAckSnapshotUpdater;

public class SendAckSnapshotUpdater : ISendAckSnapshotUpdater
{
	private readonly Action<IMessage> _unreliableSend; //Field offset: 0x10
	private readonly AckSnapshotsModel _ackSnapshotsModel; //Field offset: 0x18
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x20
	private readonly AckUpdateMessage _message; //Field offset: 0x28

	public SendAckSnapshotUpdater(Action<IMessage> unreliableSend, AckSnapshotsModel ackSnapshotsModel, IDataTickModel dataTickModel) { }

	public override void Update() { }

}

