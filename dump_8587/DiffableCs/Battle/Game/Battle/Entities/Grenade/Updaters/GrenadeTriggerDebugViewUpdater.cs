namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeTriggerDebugViewUpdater : IUpdater
{
	private const float _minRadiusPercent = 0,1; //Field offset: 0x0
	private const float _changeRadiusTime = 0,2; //Field offset: 0x0
	private readonly SetMovementModel _setMovement; //Field offset: 0x10
	private readonly ClientGrenadeTriggerModel _trigger; //Field offset: 0x18
	private readonly bool _enabled; //Field offset: 0x20
	private bool _triggerInProcess; //Field offset: 0x21
	private float _triggerRadius; //Field offset: 0x24
	private readonly float _minRadius; //Field offset: 0x28
	private readonly float _maxRadius; //Field offset: 0x2C
	private readonly float _changeRadiusSpeed; //Field offset: 0x30

	public GrenadeTriggerDebugViewUpdater(SetMovementModel setMovement, ClientGrenadeTriggerModel trigger, GrenadeDescription grenadeDescription, bool enabled) { }

	private float CalculateMaxRadius(GrenadeDescription grenadeDescription) { }

	public override void Update() { }

}

