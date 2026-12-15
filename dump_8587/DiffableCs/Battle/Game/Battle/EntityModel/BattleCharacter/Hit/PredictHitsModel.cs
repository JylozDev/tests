namespace Game.Battle.EntityModel.BattleCharacter.Hit;

public class PredictHitsModel
{
	private const long TimeDiff = 40; //Field offset: 0x0
	private readonly LinkedList<CharacterHitData> _hits; //Field offset: 0x10
	private readonly Dictionary<Int64, LinkedListNode`1<CharacterHitData>> _nodes; //Field offset: 0x18

	public PredictHitsModel() { }

	public void Add(long tickIndex, int entityId, Vector3 positionDiff) { }

	private void Clear(long tickIndex) { }

	public bool TryGet(int entityId, long tickIndex, out Vector3 positionDiff) { }

}

