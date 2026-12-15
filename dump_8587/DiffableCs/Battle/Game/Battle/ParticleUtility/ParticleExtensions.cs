namespace Game.Battle.ParticleUtility;

[Extension]
public static class ParticleExtensions
{
	private static int _intentStep; //Field offset: 0x0
	private static List<String> _modules; //Field offset: 0x8
	private static StringBuilder _stringBuilder; //Field offset: 0x10

	private static ParticleExtensions() { }

	[Extension]
	private static StringBuilder AppendModuleInfo(StringBuilder sb, ParticleSystem ps) { }

	[Extension]
	private static StringBuilder AppendParticleSystem(StringBuilder sb, ParticleSystem ps, int intent) { }

	[Extension]
	public static string GetHierarchyString(ParticleSystem ps) { }

	[Extension]
	private static StringBuilder Intent(StringBuilder sb, int intent) { }

}

