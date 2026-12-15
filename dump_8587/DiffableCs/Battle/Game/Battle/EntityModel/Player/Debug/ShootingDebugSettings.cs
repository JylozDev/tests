namespace Game.Battle.EntityModel.Player.Debug;

public static class ShootingDebugSettings
{
	private sealed class BoolPref
	{
		private readonly string _key; //Field offset: 0x10

		public bool Value
		{
			 get { } //Length: 3
			 set { } //Length: 3
		}

		public BoolPref(string name) { }

		public bool get_Value() { }

		public void set_Value(bool value) { }

	}

	public const float MinTracerLifetime = 0,1; //Field offset: 0x0
	private const string KeyPrefix = "TPSO.ShootingDebug."; //Field offset: 0x0
	private const float DefaultTracerLifetime = 3; //Field offset: 0x0
	private static readonly BoolPref Spread; //Field offset: 0x0
	private static readonly BoolPref ReloadTimer; //Field offset: 0x8
	private static readonly BoolPref AimDistance; //Field offset: 0x10
	private static readonly BoolPref Tracers; //Field offset: 0x18
	private static readonly BoolPref Recoil; //Field offset: 0x20
	private static readonly BoolPref ShotBlock; //Field offset: 0x28

	public static bool AimDistanceEnabled
	{
		 get { } //Length: 89
		 set { } //Length: 87
	}

	public static bool RecoilEnabled
	{
		 get { } //Length: 89
		 set { } //Length: 87
	}

	public static bool ReloadTimerEnabled
	{
		 get { } //Length: 89
		 set { } //Length: 87
	}

	public static bool ShotBlockEnabled
	{
		 get { } //Length: 89
		 set { } //Length: 87
	}

	public static bool SpreadEnabled
	{
		 get { } //Length: 88
		 set { } //Length: 86
	}

	public static float TracerLifetime
	{
		 get { } //Length: 9
		 set { } //Length: 3
	}

	public static bool TracersEnabled
	{
		 get { } //Length: 89
		 set { } //Length: 87
	}

	private static ShootingDebugSettings() { }

	public static bool get_AimDistanceEnabled() { }

	public static bool get_RecoilEnabled() { }

	public static bool get_ReloadTimerEnabled() { }

	public static bool get_ShotBlockEnabled() { }

	public static bool get_SpreadEnabled() { }

	public static float get_TracerLifetime() { }

	public static bool get_TracersEnabled() { }

	public static void set_AimDistanceEnabled(bool value) { }

	public static void set_RecoilEnabled(bool value) { }

	public static void set_ReloadTimerEnabled(bool value) { }

	public static void set_ShotBlockEnabled(bool value) { }

	public static void set_SpreadEnabled(bool value) { }

	public static void set_TracerLifetime(float value) { }

	public static void set_TracersEnabled(bool value) { }

}

