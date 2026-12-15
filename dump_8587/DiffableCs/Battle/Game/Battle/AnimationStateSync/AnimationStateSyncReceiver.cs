namespace Game.Battle.AnimationStateSync;

public class AnimationStateSyncReceiver : MonoBehaviour
{
	[SerializeField]
	private AnimationStateSyncSender _sender; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Layer <Layer>k__BackingField; //Field offset: 0x28

	public private Layer Layer
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AnimationStateSyncReceiver() { }

	[CompilerGenerated]
	public Layer get_Layer() { }

	[CompilerGenerated]
	private void set_Layer(Layer value) { }

	public bool TryGetNormalizedTime(int frameIndex, out float normalizedTime, out float duration) { }

}

