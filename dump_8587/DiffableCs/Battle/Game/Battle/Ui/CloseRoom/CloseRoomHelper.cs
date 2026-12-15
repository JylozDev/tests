namespace Game.Battle.Ui.CloseRoom;

public static class CloseRoomHelper
{
	[IsReadOnly]
	internal struct CloseRoomTimer
	{
		public readonly long DeltaTime; //Field offset: 0x0
		public readonly long Delay; //Field offset: 0x8
		public readonly bool IsPersonalDisconnect; //Field offset: 0x10

		public bool IsClosingSoon
		{
			 get { } //Length: 11
		}

		public CloseRoomTimer(long deltaTime, long delay, bool isPersonalDisconnect) { }

		public bool get_IsClosingSoon() { }

	}


	public static CloseRoomTimer GetTimer(BattleModel battleModel) { }

	public static bool IsClosingSoon(BattleModel battleModel) { }

}

