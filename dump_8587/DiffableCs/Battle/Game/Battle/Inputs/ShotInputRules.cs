namespace Game.Battle.Inputs;

public static class ShotInputRules
{
	public const long ActiveShotCooldownIntentionWindowTime = 45; //Field offset: 0x0

	public static int GetShotLookOffset(TimeModel timeModel, Vector3 previousTickStartLookDirection, Vector3 currentLookDirection, Vector3 shotLookDirection) { }

	public static int GetShotPlayerTimeOffset(TimeModel timeModel, long shotPlayerTs) { }

	public static int GetShotSimulatedTimeOffset(TimeModel timeModel) { }

}

