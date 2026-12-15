namespace IK;

public class CameraPositionAnimationProperty : TransformAnimationPropertyNode<PositionKey>
{

	public CameraPositionAnimationProperty() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

	internal virtual void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

