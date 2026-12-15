namespace Game.Battle;

public class PlayerHitClusterModel
{
	private readonly float _clusterDistanceSqr; //Field offset: 0x10
	private readonly float _clusterDuration; //Field offset: 0x14
	private Vector3 _lastHitPosition; //Field offset: 0x18
	private float _lastHitTime; //Field offset: 0x24
	private bool _simplifyHitVfx; //Field offset: 0x28

	public PlayerHitClusterModel(float clusterDistance, float clusterDuration) { }

	public bool ShouldSimplifyHitVfx(Vector3 position, float time) { }

}

