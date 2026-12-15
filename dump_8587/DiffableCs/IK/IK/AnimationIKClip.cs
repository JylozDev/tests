namespace IK;

[CreateAssetMenu(fileName = "AnimationIKClip", menuName = "ScriptableObjects/IK/Animation")]
public class AnimationIKClip : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<AnimationProperty> _animationProperties; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <Duration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <BlendDuration>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private bool <IsLooped>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <DurationDiv>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private float <BlendDurationDiv>k__BackingField; //Field offset: 0x30

	public private float BlendDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float BlendDurationDiv
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float Duration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float DurationDiv
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool IsLooped
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public List<AnimationProperty> Properties
	{
		 get { } //Length: 5
	}

	public AnimationIKClip() { }

	[CompilerGenerated]
	public float get_BlendDuration() { }

	[CompilerGenerated]
	public float get_BlendDurationDiv() { }

	[CompilerGenerated]
	public float get_Duration() { }

	[CompilerGenerated]
	public float get_DurationDiv() { }

	[CompilerGenerated]
	public bool get_IsLooped() { }

	public List<AnimationProperty> get_Properties() { }

	[CompilerGenerated]
	private void set_BlendDuration(float value) { }

	[CompilerGenerated]
	private void set_BlendDurationDiv(float value) { }

	[CompilerGenerated]
	private void set_Duration(float value) { }

	[CompilerGenerated]
	private void set_DurationDiv(float value) { }

	[CompilerGenerated]
	private void set_IsLooped(bool value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

