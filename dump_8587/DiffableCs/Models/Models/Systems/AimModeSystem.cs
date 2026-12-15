namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"aimModeRequest", "stateModel", "weaponModel", "aimModeModel"})]
public class AimModeSystem : System<ValueTuple`4<RequestModel`1<AimModeDescription>, IBattleCharacterStateModel, IWeaponModel, IPrimitiveModel`1<AimModeDescription>>>
{

	public AimModeSystem() { }

	protected virtual void Tick(ITick tick) { }

}

