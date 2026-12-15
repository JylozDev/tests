namespace Game.MainMenu.EditNickname;

public class EditNicknameUpdater : IUpdater
{
	private readonly PlayerInfoModel _playerInfoModel; //Field offset: 0x10
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x18
	private readonly EditNicknameView _view; //Field offset: 0x20

	public EditNicknameUpdater(UserRegionModel userRegionModel, PlayerInfoModel playerInfoModel, EditNicknameView view) { }

	public override void Update() { }

}

