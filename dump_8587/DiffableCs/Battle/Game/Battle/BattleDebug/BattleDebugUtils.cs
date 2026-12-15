namespace Game.Battle.BattleDebug;

public static class BattleDebugUtils
{
	private static readonly Dictionary<ITargetProvider, String> _targets; //Field offset: 0x0

	private static BattleDebugUtils() { }

	[Conditional("UNITY_EDITOR")]
	public static void AddTargetAction(ITargetProvider targetProvider, string id) { }

	[Conditional("UNITY_EDITOR")]
	public static void ClearTargetActions() { }

	[Conditional("UNITY_EDITOR")]
	public static void RemoveTargetAction(ITargetProvider targetProvider) { }

}

