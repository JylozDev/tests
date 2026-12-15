namespace Game.Battle.EntityModel.BreakableColliderSet;

public class CompositeBreakableAnimationView : MonoBehaviour
{
	[SerializeField]
	private BreakableBaseView[] _breakableViews; //Field offset: 0x20

	public CompositeBreakableAnimationView() { }

	public void SetAnimationIndex(BreakableColliderHitTypeViewDescription breakableHitTypeDescription) { }

	public void SetEnabledMeshRenderer(bool isEnabled) { }

	public void SetFrameBox(Vector3 frame) { }

	public void SetHit(Vector3 point, float direction, BreakableColliderHitTypeViewDescription breakableHitTypeDescription) { }

	public void SetHitVector(Vector3 normal) { }

	public void SetLocalBounds(float size) { }

	public void SetProbeUsage(MeshRenderer[] viewRenderers) { }

	public void SetTime(float time) { }

}

