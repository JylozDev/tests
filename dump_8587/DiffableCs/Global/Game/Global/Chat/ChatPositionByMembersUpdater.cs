namespace Game.Global.Chat;

public class ChatPositionByMembersUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x18
	private readonly ChatDialogView _view; //Field offset: 0x20

	public ChatPositionByMembersUpdater(PartyModel partyModel, ChatDialogView view, RegionUserBattleRoomModel battleRoomModel) { }

	public override void Update() { }

}

