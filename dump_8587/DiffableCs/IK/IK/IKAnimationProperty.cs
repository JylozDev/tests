namespace IK;

[CreateAssetMenu(fileName = "IKAnimation", menuName = "ScriptableObjects/IK/Animation_IK")]
public class IKAnimationProperty : AnimationPropertyNode<IKAnimationKey>, ISerializationCallbackReceiver
{
	[SerializeField]
	private string _target; //Field offset: 0x28
	[SerializeField]
	private string _edge; //Field offset: 0x30
	[SerializeField]
	private string _mid; //Field offset: 0x38
	[SerializeField]
	private string _root; //Field offset: 0x40
	[CompilerGenerated]
	private int <Target>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <Edge>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private int <Mid>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <Root>k__BackingField; //Field offset: 0x54

	public private int Edge
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Mid
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Root
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Target
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IKAnimationProperty() { }

	[CompilerGenerated]
	public int get_Edge() { }

	[CompilerGenerated]
	public int get_Mid() { }

	[CompilerGenerated]
	public int get_Root() { }

	[CompilerGenerated]
	public int get_Target() { }

	internal virtual void Process(AnimationPlayQueue queue, float normalizedTime) { }

	[CompilerGenerated]
	private void set_Edge(int value) { }

	[CompilerGenerated]
	private void set_Mid(int value) { }

	[CompilerGenerated]
	private void set_Root(int value) { }

	[CompilerGenerated]
	private void set_Target(int value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	internal virtual void UpdateResourcesInUse(AnimationPlayQueue queue) { }

}

