namespace Game.Battle;

public class InRoomStateSoundUpdater : IUpdater
{
	private readonly AkRoomAwareObject _roomVisitor; //Field offset: 0x10
	private readonly State _insideRoomState; //Field offset: 0x18
	private readonly State _outsideRoomState; //Field offset: 0x20
	private bool _isInRoom; //Field offset: 0x28

	public InRoomStateSoundUpdater(AkRoomAwareObject roomVisitor, State insideRoomState, State outsideRoomState) { }

	public override void Update() { }

}

