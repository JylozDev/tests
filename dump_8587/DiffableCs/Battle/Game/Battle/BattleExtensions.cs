namespace Game.Battle;

[Extension]
public static class BattleExtensions
{
	private static readonly Random _random; //Field offset: 0x0

	private static BattleExtensions() { }

	[Extension]
	public static T Random(IReadOnlyList<T> array) { }

	[Extension]
	public static Color SetAlpha(Color color, float alpha) { }

	[Extension]
	public static void SetAlpha(Graphic image, float alpha) { }

	[Extension]
	public static void Shuffle(IList<T> array) { }

	[Extension]
	public static Vector3 ToPositive(Vector3 vec) { }

	[Extension]
	public static PlayerRole ToRole(PlayerRoleDescription role) { }

}

