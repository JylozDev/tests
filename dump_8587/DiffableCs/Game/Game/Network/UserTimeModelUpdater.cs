namespace Game.Network;

public class UserTimeModelUpdater : IUpdater
{
	private readonly IUserTimeUpdater _userTimeUpdater; //Field offset: 0x10

	public UserTimeModelUpdater(IUserTimeUpdater userTimeUpdater) { }

	public override void Update() { }

}

