namespace Game.Battle.Emotion.InputHandlers;

public class EmotionAimInputUpdater : IUpdater
{
	private readonly InputAction _lookAction; //Field offset: 0x10
	private readonly EmotionAimModel _aimModel; //Field offset: 0x18
	private readonly float _maxDistance; //Field offset: 0x20

	public EmotionAimInputUpdater(InputAction lookAction, EmotionAimModel aimModel, float maxDistance) { }

	public override void Update() { }

}

