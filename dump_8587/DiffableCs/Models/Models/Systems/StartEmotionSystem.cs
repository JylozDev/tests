namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "emotionRequest", "emotionModel", "characterInterruptModel", "validationModel", "becomeRobberModel", "arrestTargetModel", "customizationModel", null})]
public class StartEmotionSystem : System<ValueTuple`8<Int32, RequestModel`1<EmotionDescription>, EmotionModel, CharacterInterruptModel, CharacterValidationModel, BecomeRobberModel, ArrestTargetModel, ValueTuple`1<ICustomizationModel>>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38
	private readonly IBattleSystemsAnalyticsModel _analyticsModel; //Field offset: 0x40
	private readonly ContentCacheModel _contentCacheModel; //Field offset: 0x48

	public StartEmotionSystem(IWorldInterruptModel worldInterruptModel, IBattleSystemsAnalyticsModel analyticsModel, ContentCacheModel contentCacheModel) { }

	protected virtual void Tick(ITick tick) { }

}

