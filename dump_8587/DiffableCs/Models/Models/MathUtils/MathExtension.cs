namespace Models.MathUtils;

public static class MathExtension
{
	public const float Deg2Rad = 0,01745329; //Field offset: 0x0
	public const float Rad2Deg = 57,29578; //Field offset: 0x0
	public const float Eps = 3,402824E-38; //Field offset: 0x0

	public static bool Approximately(float a, float b) { }

	public static float Clamp(float value, float min, float max) { }

	public static int Clamp(int value, int min, int max) { }

	public static float Clamp01(float value) { }

	public static float Clamp1(float value) { }

	public static float DeltaAngle(float current, float target) { }

	public static float DeltaAngleRad(float current, float target) { }

	public static float InverseLerp(float a, float b, float value) { }

	public static float Lerp(float a, float b, float t) { }

	public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { }

	public static float LerpAngle(float a, float b, float t) { }

	public static float LerpAngleRad(float a, float b, float t) { }

	public static float LerpUnclamped(float a, float b, float t) { }

	public static long MoveTowards(long current, long target, long maxDelta) { }

	public static float MoveTowards(float current, float target, float maxDelta) { }

	public static float MoveTowardsRad(float current, float target, float maxDelta) { }

	public static int NextPowerOfTwo(int n) { }

	public static float Repeat(float t, float length) { }

	public static float Sign(float f) { }

}

