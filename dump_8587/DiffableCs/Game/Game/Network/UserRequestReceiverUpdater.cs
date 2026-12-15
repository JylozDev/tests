namespace Game.Network;

public class UserRequestReceiverUpdater : IUpdater
{
	private readonly IRoomConnection _connection; //Field offset: 0x10
	private readonly IData _userData; //Field offset: 0x18
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x20
	private readonly IReadBinarySerializer _fromSerializer; //Field offset: 0x28
	private readonly IReadBinarySerializer _updateSerializer; //Field offset: 0x30
	private readonly ClientServerShiftModel _shiftModel; //Field offset: 0x38

	public UserRequestReceiverUpdater(IRoomConnection connection, IData userData, UserTimeModel timeModel, ReceivedRequestsModel receivedRequestsModel) { }

	private void AddClientServerShift(long serverTs, long clientReceiveTs, long rtt) { }

	private void ResetTime(long serverTs, long clientReceiveTs, int rtt) { }

	public override void Update() { }

}

