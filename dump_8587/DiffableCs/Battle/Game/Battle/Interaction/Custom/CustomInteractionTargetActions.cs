namespace Game.Battle.Interaction.Custom;

public class CustomInteractionTargetActions
{
	private readonly CustomInteractionView _view; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IReadOnlyDictionary<Int32, BattleCharacterEntityView> _characterEntityViews; //Field offset: 0x20
	private readonly CharacterSexesViewDescription _sexesViewDescription; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly long _cooldownDuration; //Field offset: 0x40
	[CompilerGenerated]
	private readonly TargetAction <Interact>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ClientCooldownModel <CooldownModel>k__BackingField; //Field offset: 0x50

	public ClientCooldownModel CooldownModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetAction Interact
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomInteractionTargetActions(CustomInteractionView view, GlobalModel globalModel, BattleModel battleModel, TargetPriorityViewDescription targetPriorityViewDescription, CharacterSexesViewDescription sexesViewDescription, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterEntityViews) { }

	[CompilerGenerated]
	public ClientCooldownModel get_CooldownModel() { }

	[CompilerGenerated]
	public TargetAction get_Interact() { }

	private void OnInteract() { }

	private void PostInteractSound() { }

	private bool TryGetInteractSoundEmitter(int playerId, out GameObject emitter) { }

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id) { }

}

