namespace Game.Start;

public class StopSoundBeforeQuittingUpdater : IUpdater
{
	private readonly EndGameModel _endGameModel; //Field offset: 0x10
	private bool _isEndGame; //Field offset: 0x18

	public StopSoundBeforeQuittingUpdater(EndGameModel endGameModel) { }

	public override void Update() { }

}

