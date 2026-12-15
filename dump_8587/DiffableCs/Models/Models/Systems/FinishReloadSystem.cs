namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"reload", "stateModel", "reloadParamsModel", "validationModel"})]
public class FinishReloadSystem : System<ValueTuple`4<WeaponReloadModel, IBattleCharacterStateModel, ReloadParamsModel, CharacterValidationModel>>
{

	public FinishReloadSystem() { }

	private void Cast(ReloadParamsModel reloadParamsModel, WeaponReloadModel reload, WeaponDescription weapon) { }

	private void StopReload(WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel) { }

	protected virtual void Tick(ITick tick) { }

}

