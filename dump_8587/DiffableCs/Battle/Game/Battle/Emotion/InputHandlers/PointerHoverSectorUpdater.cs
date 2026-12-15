namespace Game.Battle.Emotion.InputHandlers;

public class PointerHoverSectorUpdater : IUpdater
{
	private const float _fullCircle = 360; //Field offset: 0x0
	private readonly PointerHoverButtonView _backgroundView; //Field offset: 0x10
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x18
	private readonly bool _isFirstItemInCenter; //Field offset: 0x20
	private readonly bool _isClockwise; //Field offset: 0x21
	private readonly RectTransform _rect; //Field offset: 0x28
	private readonly float _sectorAngle; //Field offset: 0x30
	private readonly float _minDistanceSqr; //Field offset: 0x34
	private readonly float _maxDistanceSqr; //Field offset: 0x38

	public PointerHoverSectorUpdater(PointerHoverButtonView backgroundView, SectorInputModel sectorInputModel, float areaMinDistance, float areaMaxDistance, int sectorAmount, bool isFirstItemInCenter, bool isClockwise) { }

	private Vector2 GetPosition() { }

	public override void Update() { }

}

