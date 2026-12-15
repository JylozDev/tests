namespace IK;

[CreateAssetMenu(fileName = "PositionAnimation", menuName = "ScriptableObjects/IK/Animation_Position")]
public class PositionAnimationProperty : TransformAnimationPropertyNode<PositionKey>
{

	public PositionAnimationProperty() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

}

