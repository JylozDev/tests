namespace Game.Global.Analytics;

public class AnalyticsBatchSendUpdater : IUpdater
{
	private readonly IFluentAnalyticsBatchProvider _batchProvider; //Field offset: 0x10
	private readonly float _sendDelay; //Field offset: 0x18
	private int _pendingRequestsCount; //Field offset: 0x1C
	private float _nextSendTime; //Field offset: 0x20

	public AnalyticsBatchSendUpdater(IFluentAnalyticsBatchProvider batchProvider, TimeSpan sendDelay) { }

	public override void Update() { }

}

