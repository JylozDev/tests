namespace Models.Models.Achievement;

public class AchievementsModel
{
	private readonly AchievementsData _achievementsData; //Field offset: 0x10

	public AchievementsModel(AchievementsData achievementsData) { }

	public void Clear() { }

	public void DiscardProgressOnIncompleteRealmAchievements() { }

	public int GetProgress(AchievementDescription achievement) { }

	public void IncProgress(AchievementDescription achievement, int amount, out bool isCompleted) { }

	public bool IsCompleted(AchievementDescription achievement) { }

}

