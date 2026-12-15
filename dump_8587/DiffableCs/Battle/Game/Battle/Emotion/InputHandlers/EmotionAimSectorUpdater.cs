namespace Game.Battle.Emotion.InputHandlers;

public class EmotionAimSectorUpdater : IUpdater
{
	private const float _fullCircle = 360; //Field offset: 0x0
	private readonly EmotionAimModel _aimModel; //Field offset: 0x10
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x18
	private readonly bool _isFirstItemInCenter; //Field offset: 0x20
	private readonly bool _isClockwise; //Field offset: 0x21
	private readonly float _sectorAngle; //Field offset: 0x24
	private readonly float _deadZoneDistanceSqr; //Field offset: 0x28
	private readonly int _sectorAmount; //Field offset: 0x2C

	public EmotionAimSectorUpdater(EmotionAimModel aimModel, SectorInputModel sectorInputModel, float deadZoneDistance, int sectorAmount, bool isFirstItemInCenter, bool isClockwise) { }

	public override void Update() { }

}

