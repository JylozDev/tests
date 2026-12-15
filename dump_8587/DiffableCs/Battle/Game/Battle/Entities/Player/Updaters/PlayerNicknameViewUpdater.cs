namespace Game.Battle.Entities.Player.Updaters;

public class PlayerNicknameViewUpdater : IUpdater
{
	private readonly KeyboardMemberPanelView _uiView; //Field offset: 0x10
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x18
	private string _nickname; //Field offset: 0x20

	public PlayerNicknameViewUpdater(KeyboardMemberPanelView uiView, PublicIdModel publicIdModel) { }

	public override void Update() { }

}

