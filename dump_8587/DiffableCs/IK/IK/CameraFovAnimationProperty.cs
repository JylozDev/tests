namespace IK;

[CreateAssetMenu(fileName = "CameraAnimation", menuName = "ScriptableObjects/IK/Animation_Camera")]
public class CameraFovAnimationProperty : TransformAnimationPropertyNode<CameraFovPropertyKey>
{

	public CameraFovAnimationProperty() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

	internal virtual void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

