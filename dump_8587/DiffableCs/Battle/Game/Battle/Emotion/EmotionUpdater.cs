namespace Game.Battle.Emotion;

public class EmotionUpdater : IUpdater
{
	private readonly EmotionDialogModel _emotionDialogModel; //Field offset: 0x10
	private readonly StateElementBase _emotionState; //Field offset: 0x18
	private bool _isVisible; //Field offset: 0x20

	public EmotionUpdater(EmotionDialogModel emotionDialogModel, StateElementBase emotionState) { }

	public override void Update() { }

}

