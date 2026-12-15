namespace Game.Global.Reputation;

public static class ReputationRule
{

	public static ValueTuple<ILoadedContent`1<Sprite>, RarityItem> GetAwardItemInfo(ImprisonmentAwardItemDescription description, CharacterSexDescription sexData, GlobalScreenContent globalScreenContent, CustomizerViewDescription customizerViewDescription) { }

	public static IconType GetAwardItemState(ImprisonmentAwardItemDescription itemDescription) { }

	public static void GetAwardOnInitialize(ReputationDialogModel dialogModel, SkinCenterModel skinCenterModel, out int awardSetIndex, out ImprisonmentAwardItemDescription itemDescription) { }

	public static ImprisonmentAwardItemDescription GetFinalAwardItemDescription(int awardSetIndex, CharacterSexDescription characterSex) { }

	public static ImprisonmentAwardItemDescription GetFirstAwardItemDescription(int awardSetIndex, CharacterSexDescription characterSex) { }

	public static ValueTuple<Int32, Int32, ImprisonmentAwardItemDescription, Boolean> GetNewAwardSet(SkinCenterModel skinCenterModel, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null) { }

	public static ValueTuple<Int32, Int32, ImprisonmentAwardItemDescription, Boolean> GetNewTattooAwardSet(SkinCenterModel skinCenterModel, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null) { }

	public static ValueTuple<Int32, Int32, Int32> GetReputationItemIndexes(ImprisonmentAwardItemDescription targetDescription) { }

	public static int GetRequiredImprisonmentYears(TattooDescription tattooDescription, int sectionIndex) { }

	public static ImprisonmentAwardItemDescription GetRewardToUnlockTutorial() { }

	public static bool HasUnseenActiveImprisonmentAward(int imprisonmentYears, CharacterSexDescription characterSex, PlayerPrefsModel playerPrefsModel) { }

	public static bool IsNewReputationItem(ImprisonmentAwardItemDescription description, ReputationPrefsData data) { }

	public static bool IsOwnerAwardItem(ImprisonmentAwardItemDescription itemDescription, SkinCenterModel skinCenterModel, TattooDescription tattooDescription, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null) { }

	public static bool IsSuitableSkin(ImprisonmentAwardItemDescription description, CharacterSexDescription characterSex) { }

	public static void SetIsNewReputationItem(ImprisonmentAwardItemDescription description, ReputationPrefsData data) { }

	public static bool TryFindAwardSet(string startItemId, out int awardSetIndex, out int sectionIndex, out ImprisonmentAwardItemDescription itemDescription) { }

	public static bool TryGetAwardTattooDescription(ImprisonmentAwardItemDescription itemDescription, out TattooDescription tattooDescription) { }

	public static bool TryGetBodySkinByCharacterSex(int awardSetIndex, int sectionIndex, CharacterSexDescription characterSex, out ImprisonmentAwardItemDescription itemDescription) { }

	public static bool TryGetNewTattooAwardSetIndexes(CharacterSexDescription characterSex, SkinCenterModel skinCenterModel, out int awardSetIndex, out int sectionIndex, out int descriptionIndex, out ImprisonmentAwardItemDescription itemDescription, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null) { }

	public static bool TryGetNextTattooAwardSetIndexes(CharacterSexDescription characterSex, SkinCenterModel skinCenterModel, out int awardSetIndex, out int sectionIndex, out int descriptionIndex, out ImprisonmentAwardItemDescription itemDescription) { }

}

