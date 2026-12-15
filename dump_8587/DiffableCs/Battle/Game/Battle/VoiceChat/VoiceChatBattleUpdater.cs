namespace Game.Battle.VoiceChat;

public class VoiceChatBattleUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x20
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly IUpdater _logUpdater; //Field offset: 0x40
	private IRegisterDisposable _registerDisposable; //Field offset: 0x48
	private IUpdater[] _updaters; //Field offset: 0x50
	private bool _canUpdate; //Field offset: 0x58
	private ProductUserId _roomCachedProductUserId; //Field offset: 0x60

	public VoiceChatBattleUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, RoomConnectionInfo battleConnectionInfo, INow now, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

