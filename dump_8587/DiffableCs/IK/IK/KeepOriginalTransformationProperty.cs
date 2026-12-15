namespace IK;

public class KeepOriginalTransformationProperty : AnimationProperty
{
	[SerializeField]
	private TransformReference _transformReference; //Field offset: 0x20

	public KeepOriginalTransformationProperty() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

	internal virtual void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

