namespace IK;

public class AnimatorIKWeightManager : MonoBehaviour, ISetIKWeight
{
	private struct AccumulatedWeight
	{
		public float TotalWeight; //Field offset: 0x0
		public float TotalStateWeight; //Field offset: 0x4

	}

	private struct Entry
	{
		public float LayerWeight; //Field offset: 0x0
		public float InLayerWeight; //Field offset: 0x4
		public float InLayerStateWeight; //Field offset: 0x8
		public int LayerIndex; //Field offset: 0xC

	}

	private static readonly Int32[] _buffer; //Field offset: 0x0
	private readonly AccumulatedWeight[] _accumulatedWeights; //Field offset: 0x20
	private readonly Entry[] _entries; //Field offset: 0x28

	private static AnimatorIKWeightManager() { }

	public AnimatorIKWeightManager() { }

	private override void IK.ISetIKWeight.SetWeight(TargetIK layer, float ikWeight, float stateWeight, int layerIndex, float layerWeight) { }

	private static Span<Int32> IndexOf(TargetIK targetIK) { }

	private void RecalculateWeightsAcrossLayers(float accumulatedTotalWeight, float accumulatedTotalStateWeight, Entry entry, out float totalWeight, out float totalStateWeight) { }

	public bool TryGetWeight(TargetIK layer, out float weight, out float stateWeightTotal) { }

	private void Update() { }

}

