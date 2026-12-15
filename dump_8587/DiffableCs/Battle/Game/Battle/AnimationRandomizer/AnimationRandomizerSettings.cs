namespace Game.Battle.AnimationRandomizer;

[CreateAssetMenu(menuName = "Animation/Randomizer", fileName = "AnimationRandomizer")]
public class AnimationRandomizerSettings : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<WeightedIndex> _weightItems; //Field offset: 0x18
	private WeightedIndexes _weightedIndexes; //Field offset: 0x20
	private Random _random; //Field offset: 0x28
	private float _totalWeight; //Field offset: 0x30

	public AnimationRandomizerSettings() { }

	public int Randomize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

