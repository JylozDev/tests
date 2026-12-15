namespace Game.Battle.Achievement;

public class AchievementStickersHighlightViewUpdater : IUpdater
{
	private readonly AchievementsDialogModel _dialogModel; //Field offset: 0x10
	private readonly AchievementSticker[] _stickers; //Field offset: 0x18

	public AchievementStickersHighlightViewUpdater(AchievementsDialogModel dialogModel, AchievementSticker[] stickers) { }

	public override void Update() { }

}

