namespace Game.Battle.Player;

public class PredictionExtraTimeModelUpdater : IUpdater
{
	private readonly TimeModel _time; //Field offset: 0x10
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x18

	public PredictionExtraTimeModelUpdater(TimeModel time, PredictionExtraTimeModel predictionExtraTimeModel) { }

	public override void Update() { }

}

