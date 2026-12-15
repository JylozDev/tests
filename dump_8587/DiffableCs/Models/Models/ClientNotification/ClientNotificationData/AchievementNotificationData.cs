namespace Models.ClientNotification.ClientNotificationData;

public class AchievementNotificationData : CompositeData, IPrimitiveData<AchievementUnlocked>, IData
{
	private readonly IPrimitiveData<AchievementDescription> _achievement; //Field offset: 0x20

	public override AchievementUnlocked Value
	{
		 get { } //Length: 223
		 set { } //Length: 196
	}

	public AchievementNotificationData() { }

	public override AchievementUnlocked get_Value() { }

	public override void set_Value(AchievementUnlocked value) { }

}

