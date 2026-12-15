namespace Game.Battle.UiUpdater;

public class NetworkIssuesViewUpdater : IUpdater
{
	internal enum NetworkIssueTypes : int
	{
		None = 0,
		NoConnection = 1,
		Error = 2,
	}

	private const int _pingThreshold = 185; //Field offset: 0x0
	private const float _packetsLossThreshold = 0,08; //Field offset: 0x0
	private const float _inputLossThreshold = 0,08; //Field offset: 0x0
	private readonly NetworkConnectionStatusModel _networkConnectionStatusModel; //Field offset: 0x10
	private readonly NetworkIssuesView _networkIssuesView; //Field offset: 0x18

	public NetworkIssuesViewUpdater(NetworkConnectionStatusModel networkConnectionStatusModel, NetworkIssuesView networkIssuesView) { }

	public override void Update() { }

}

