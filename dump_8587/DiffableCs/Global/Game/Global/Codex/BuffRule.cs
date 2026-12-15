namespace Game.Global.Codex;

public static class BuffRule
{
	private const int _soloPartySize = 1; //Field offset: 0x0
	private const int _duoPartySize = 2; //Field offset: 0x0

	public static float CalculateProgress(long duration, long endTs, bool isIncrease, INow now) { }

	public static bool TryGetPartyBuff(BattlePartyModeDescription battlePartyMode, int partySize, out CodexBuffsDescription buff) { }

}

