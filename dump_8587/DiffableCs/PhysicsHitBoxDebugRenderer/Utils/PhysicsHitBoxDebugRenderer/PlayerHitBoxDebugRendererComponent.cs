namespace Utils.PhysicsHitBoxDebugRenderer;

public class PlayerHitBoxDebugRendererComponent : MonoBehaviour
{
	public bool DrawShapes; //Field offset: 0x20
	public bool DrawLocalAABB; //Field offset: 0x21
	public bool DrawGlobalAABB; //Field offset: 0x22
	[Header("Caution! May cause significant fps drop")]
	public bool DrawInterpolated; //Field offset: 0x23
	public bool DrawPredictedPlayer; //Field offset: 0x24
	private readonly IPlayerHitBoxDebugRenderer _playerHitBoxDebugRenderer; //Field offset: 0x28
	private HitBoxesModel _hitBoxesModel; //Field offset: 0x30
	private HitBoxesModel _playerDebugHitBoxesModel; //Field offset: 0x38
	private Func<PhysicsBodyId> _getPlayerBodyId; //Field offset: 0x40
	private TimeModel _time; //Field offset: 0x48
	private HitBoxesData _interpolatedHitBoxes; //Field offset: 0x50
	private HitBoxesData _interpolatedPlayerHitBoxes; //Field offset: 0x58

	public PlayerHitBoxDebugRendererComponent() { }

	public void Clear() { }

	private void ClearHitBoxes(HitBoxesData hitBoxesData) { }

	private HitBoxesData GetDebugHitBoxes(HitBoxesModel hitBoxesModel, HitBoxesData interpolatedData, bool isInterpolated, long now) { }

	private HitBoxesData GetInterpolatedHitBoxes(HitBoxesModel hitBoxesModel, HitBoxesData hitBoxesData, long now) { }

	public void Init(HitBoxesModel hitBoxesModel, HitBoxesModel playerDebugHitBoxesModel, Func<PhysicsBodyId> getPlayerBodyId, TimeModel time) { }

}

