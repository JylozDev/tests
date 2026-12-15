namespace Models.References.VigilantNpc;

public static class VigilantNpcProgressDescription
{
	public static int MaxProgress; //Field offset: 0x0
	public static int TickProgressHeatAmount; //Field offset: 0x4
	public static int TickProgressChillAmount; //Field offset: 0x8
	public static long CallStartDelay; //Field offset: 0x10
	public static long CallDuration; //Field offset: 0x18
	public static long CallCooldown; //Field offset: 0x20
	public static long AlarmToDetectDuration; //Field offset: 0x28
	private static float ThreatenAngle; //Field offset: 0x30
	public static float ThreatenCosAngle; //Field offset: 0x34
	public static long HandsUpThreatenDuration; //Field offset: 0x38
	public static long HandsUpMeleeHitDuration; //Field offset: 0x40

	private static VigilantNpcProgressDescription() { }

}

