namespace IK;

public abstract class AnimationPropertyKey
{
	[Range(0, 1)]
	[SerializeField]
	public float Time; //Field offset: 0x10

	protected AnimationPropertyKey() { }

}

