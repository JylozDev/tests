namespace Game.Network;

public class UserInitUpdater : IUpdater
{
	private readonly ReceivedRequestsModel _userReceivedRequestsModel; //Field offset: 0x10
	private readonly ReceivedRequestsModel _regionUserReceivedRequestsModel; //Field offset: 0x18
	private readonly InitedModel _userInitedModel; //Field offset: 0x20
	private readonly InitedModel _regionUserInitedModel; //Field offset: 0x28
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x30

	public UserInitUpdater(ReceivedRequestsModel userReceivedRequestsModel, ReceivedRequestsModel regionUserReceivedRequestsModel, InitedModel userInitedModel, InitedModel regionUserInitedModel, UserRegionModel userRegionModel) { }

	public override void Update() { }

}

