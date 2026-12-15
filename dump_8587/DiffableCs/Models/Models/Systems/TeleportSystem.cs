namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "teleportRequest", "Position", "LookDirection"})]
public class TeleportSystem : System<ValueTuple`2<Int32, RequestModel`1<ValueTuple`2<Vector3, Vector3>>>>
{
	private readonly TeleportWorldModel _teleportWorldModel; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	public TeleportSystem(TeleportWorldModel teleportWorldModel, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void Tick(ITick tick) { }

}

