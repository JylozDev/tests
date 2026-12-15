namespace Game.Global.Chat;

public class PrivateChatListUpdater : IUpdater
{
	private readonly PrivateChatUsersData _usersData; //Field offset: 0x10
	private readonly BlacklistData _blacklistData; //Field offset: 0x18
	private readonly PrivateChatChannelsModel _chatChannels; //Field offset: 0x20
	private readonly List<Int64> _toRemove; //Field offset: 0x28
	private readonly PrivateChatContext _privateChatContext; //Field offset: 0x30
	private readonly ChatAccessRules _accessRules; //Field offset: 0x38

	public PrivateChatListUpdater(PrivateChatUsersData usersData, BlacklistData blacklistData, GlobalModel globalModel, IRoomConnection userRoom) { }

	public override void Update() { }

}

