namespace Game.Battle.AnimationStateSync;

public class AnimationStateSyncSender : MonoBehaviour
{
	private struct Data
	{
		public float NormalizedTime; //Field offset: 0x0
		public float Duration; //Field offset: 0x4
		public int FrameIndex; //Field offset: 0x8
		public int TopMostLayerIndex; //Field offset: 0xC

	}

	internal enum Layer : int
	{
		Layer0 = 0,
		Layer1 = 1,
		Layer2 = 2,
		Layer3 = 3,
	}

	private readonly Data[] _data; //Field offset: 0x20

	public AnimationStateSyncSender() { }

	public void SetNormalizedTime(Layer layer, float nt, int layerIndex, int frameIndex, float duration) { }

	public bool TryGetNormalizedTime(Layer layer, int frameIndex, out float normalizedTime, out float duration) { }

}

