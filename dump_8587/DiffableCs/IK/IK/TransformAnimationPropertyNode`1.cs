namespace IK;

public abstract class TransformAnimationPropertyNode : AnimationPropertyNode<T>, ISerializationCallbackReceiver
{
	[SerializeField]
	private string _transformName; //Field offset: 0x0
	[CompilerGenerated]
	private int <TransformName>k__BackingField; //Field offset: 0x0

	public private int TransformName
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected TransformAnimationPropertyNode`1() { }

	[CompilerGenerated]
	public int get_TransformName() { }

	[CompilerGenerated]
	private void set_TransformName(int value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	internal virtual void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

