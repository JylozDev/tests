namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"health", "knockoutModel", "restoreHealth", "role"})]
public class HealthAutoRestoreSystem : System<ValueTuple`4<HealthModel, KnockoutModel, RestoreHealthModel, IPrimitiveModel`1<PlayerRoleDescription>>>
{

	public HealthAutoRestoreSystem() { }

	protected virtual void Tick(ITick tick) { }

}

