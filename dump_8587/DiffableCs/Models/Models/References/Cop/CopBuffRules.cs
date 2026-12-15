namespace Models.References.Cop;

public static class CopBuffRules
{

	public static bool HasBuff(IPrimitiveModel<Int64> model, long now) { }

	public static bool IsEndless(IPrimitiveModel<Int64> model) { }

	public static void SetCryBuffTemporary(IPrimitiveModel<Int64> model, long now) { }

	public static void SetEndless(IPrimitiveModel<Int64> model) { }

	public static void SetReinforcementBuffTemporary(IPrimitiveModel<Int64> model, long now) { }

	public static void SetSirenBuffTemporary(IPrimitiveModel<Int64> model, long now) { }

	public static void StopBuff(IPrimitiveModel<Int64> model) { }

}

