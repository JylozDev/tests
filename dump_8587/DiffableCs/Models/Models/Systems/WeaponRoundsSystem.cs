namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"shotEvent", "weaponMagazine"})]
public class WeaponRoundsSystem : System<ValueTuple`2<IEventModel, WeaponMagazineModel>>
{

	public WeaponRoundsSystem() { }

	protected virtual void Tick(ITick tick) { }

}

