namespace IK;

[CreateAssetMenu(fileName = "RotationAnimation", menuName = "ScriptableObjects/IK/Animation_Rotation")]
public class RotationAnimationProperty : TransformAnimationPropertyNode<RotationKey>
{

	public RotationAnimationProperty() { }

	private void OnValidate() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

}

