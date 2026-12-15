namespace Game.Battle.BreakableCollider;

public class BreakableColliderHitTypeViewDescriptions : ViewDescriptions<BreakableColliderHitTypeDescription, BreakableColliderHitTypeViewDescription>
{
	[SerializeField]
	private List<BreakableColliderItemViewDescription> _customViewDescriptions; //Field offset: 0x28
	private readonly Dictionary<String, BreakableColliderItemViewDescription> _customViewDescriptionsDictionary; //Field offset: 0x30
	[SerializeField]
	private List<BreakableEffectItemViewDescription> _customEffects; //Field offset: 0x38
	private readonly Dictionary<String, BreakableEffectItemViewDescription> _customEffectsDictionary; //Field offset: 0x40

	public BreakableColliderHitTypeViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	public BreakableColliderHitTypeViewDescription GetBreakableColliderHitTypeViewDescription(BreakableColliderDescription breakableColliderDescription, BreakableColliderHitTypeDescription breakableColliderHitTypeDescription) { }

	public BreakableColliderHitTypeViewDescription GetBreakableEffectHitTypeViewDescription(BreakableEffectViewDescription breakableEffectViewDescription, BreakableColliderHitTypeDescription breakableColliderHitTypeDescription) { }

}

