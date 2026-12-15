namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"shotEvent", "weaponSpreadStateModel", "spreadModel", "weaponModel"})]
public class WeaponSpreadSystem : System<ValueTuple`4<IEventModel, WeaponSpreadArgsModel, IPrimitiveModel`1<Single>, IWeaponModel>>
{
	private const float _eps = 1E-05; //Field offset: 0x0

	public WeaponSpreadSystem() { }

	private float Clamp(float value, float min, float max) { }

	protected virtual void Tick(ITick tick) { }

}

