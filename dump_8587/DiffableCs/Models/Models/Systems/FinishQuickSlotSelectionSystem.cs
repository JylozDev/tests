namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"quickSlotSelectProgress", "stateModel", "validationModel"})]
public class FinishQuickSlotSelectionSystem : System<ValueTuple`3<QuickSlotSelectProgressModel, IBattleCharacterStateModel, CharacterValidationModel>>
{

	public FinishQuickSlotSelectionSystem() { }

	protected virtual void Tick(ITick tick) { }

}

