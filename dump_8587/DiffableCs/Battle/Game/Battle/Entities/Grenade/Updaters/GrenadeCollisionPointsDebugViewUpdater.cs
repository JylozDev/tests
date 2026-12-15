namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeCollisionPointsDebugViewUpdater : IUpdater
{
	private const float _contactPointRadius = 0,2; //Field offset: 0x0
	private const float _normalLength = 0,5; //Field offset: 0x0
	private readonly GrenadeCollisionPointModel _collisionPoint; //Field offset: 0x10
	private readonly bool _enabled; //Field offset: 0x18
	private readonly bool _debugAdditionalData; //Field offset: 0x19
	private readonly List<ValueTuple`3<Vector3, Vector3, Color>> _collisionPoints; //Field offset: 0x20
	private readonly Color[] _collisionPointsColor; //Field offset: 0x28
	private readonly Color _defaultSurfaceTypeColor; //Field offset: 0x30
	private readonly Dictionary<Byte, Color> _surfaceTypeColors; //Field offset: 0x40

	public GrenadeCollisionPointsDebugViewUpdater(GrenadeCollisionPointModel collisionPoint, bool enabled, bool debugAdditionalData) { }

	public override void Update() { }

}

