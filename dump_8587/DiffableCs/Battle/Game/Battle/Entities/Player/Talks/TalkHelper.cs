namespace Game.Battle.Entities.Player.Talks;

public static class TalkHelper
{

	internal static bool CanVariantInput(TalkInternalModel model, TalkDialogView view) { }

	[CanBeNull]
	private static LocalizedString GetAvailableForRoleDescription(UnavailableTargetActionsKeys unavailableKeys, List<IdentifiedProperty`1<PlayerRoleDescription>> talkRoles) { }

	internal static string GetIconHint(UseHintViewDescription description, IconHintEnum hint) { }

	internal static float InverseLerp(long from, long to, long time) { }

	internal static bool IsNpcBuildingInAlarm(WorldEntitiesModel worldEntitiesModel, VigilantNpcModel vigilantNpcModel) { }

	internal static bool IsTalkAvailable(VigilantNpcModel model) { }

	internal static void ManualSkipTalkPhrase(TalkInternalModel model, TalkDialogView view) { }

	[Conditional("UNITY_EDITOR")]
	public static void OnDrawTalkCameraGizmos(GameObject camera) { }

	public static void TalkAction(BattleModel battleModel, TalkViewDescriptions description, TalkDescription talkDescription, LocalizedString targetName, int entityId, TalkDialogSceneView talkDialogSceneView) { }

	internal static void TriggerVariant(TalkInternalModel model, TalkDialogModel dialogModel, RuntimeNode node) { }

	public static bool ValidateTalkAction(BattleCharacterModel player, WorldEntitiesModel worldEntitiesModel, TalkViewDescriptions description, TargetAction action, UnavailableTargetActionsKeys unavailableKeys, TalkDescription talkDescription, LocalizedString talkInappropriateRole, VigilantNpcModel vigilantNpcModel) { }

}

