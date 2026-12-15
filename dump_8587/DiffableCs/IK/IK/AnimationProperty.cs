namespace IK;

public abstract class AnimationProperty : ScriptableObject
{
	[SerializeField]
	public VisibleDistance Distance; //Field offset: 0x18

	protected AnimationProperty() { }

	internal abstract void Process(AnimationPlayQueue queue, float normalizedTime) { }

	internal abstract void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

