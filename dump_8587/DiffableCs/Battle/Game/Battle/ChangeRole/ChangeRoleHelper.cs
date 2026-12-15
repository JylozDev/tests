namespace Game.Battle.ChangeRole;

public static class ChangeRoleHelper
{

	public static bool AnyMemberPartyDetained(PartyModel partyModel) { }

	public static bool AnyMemberPartyDisabled(PartyModel partyModel) { }

	public static bool AnyMemberPartySwimming(PartyModel partyModel) { }

	public static bool CanBecomeCopOrCitizen(BattleModel battleModel, PartyModel party, LocalizationKeys localizationKeys, InteractRaycastModel interactRaycastModel, out LocalizedString invalidNotify) { }

	public static LocalizedString GetCopErrorsResponse(LocalizationKeys localizationKeys, string messageName, string reason) { }

	private static LocalizedString GetInvalidNotify(CheckCharacterError error, bool isPlayer, BattleCharacterModel player, LocalizationKeys localizationKeys) { }

}

