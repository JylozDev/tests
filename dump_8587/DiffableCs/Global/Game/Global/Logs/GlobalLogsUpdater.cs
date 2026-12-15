namespace Game.Global.Logs;

public class GlobalLogsUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public GlobalLogsUpdater(GlobalModel globalModel, AuthorizationInfo authorizationInfo) { }

	public override void Update() { }

}

