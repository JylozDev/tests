namespace Game.Battle.Emotion.Updaters;

public class EmotionActionUpdater : IUpdater
{
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x10
	private readonly EmotionButtonActions _emotionButtonActions; //Field offset: 0x18

	public EmotionActionUpdater(SectorInputModel sectorInputModel, EmotionButtonActions emotionButtonActions) { }

	public override void Update() { }

}

