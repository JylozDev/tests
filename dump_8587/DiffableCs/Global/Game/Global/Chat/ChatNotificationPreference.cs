namespace Game.Global.Chat;

[Flags]
public enum ChatNotificationPreference : int
{
	None = 0,
	Hud = 1,
	Sound = 2,
}

