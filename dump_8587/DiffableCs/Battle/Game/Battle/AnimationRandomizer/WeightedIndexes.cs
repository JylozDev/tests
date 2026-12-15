namespace Game.Battle.AnimationRandomizer;

public class WeightedIndexes
{
	private readonly IReadOnlyList<WeightedIndex> _weightedIndexes; //Field offset: 0x10
	private readonly int _weightTotal; //Field offset: 0x18

	public WeightedIndexes(IReadOnlyList<WeightedIndex> weightedIndexes) { }

	public int GetIndex(Random random) { }

}

