namespace Game.Battle.Entities.Player.Models;

public class ClientImmunePopupModel
{
	internal enum DamageType : byte
	{
		Shot = 0,
		Grenade = 1,
		Melee = 2,
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Position", "Type"})]
	private readonly Dictionary<BattleCharacterModel, ValueTuple`2<Vector3, DamageType>> _dictionary; //Field offset: 0x10

	public ClientImmunePopupModel() { }

	public void Add(BattleCharacterModel model, Vector3 position, DamageType damageType) { }

	public void Clear() { }

	public Enumerator<BattleCharacterModel, ValueTuple<Vector3, DamageType>> GetEnumerator() { }

}

