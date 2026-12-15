namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleComplexSelector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StyleSelector, String> <>9__23_0; //Field offset: 0x8
		public static Predicate<StyleSelectorPart> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <CalculateHashes>b__26_0(StyleSelectorPart p) { }

		internal string <ToString>b__23_0(StyleSelector x) { }

	}

	private struct PseudoStateData
	{
		public readonly PseudoStates state; //Field offset: 0x0
		public readonly bool negate; //Field offset: 0x4

		public PseudoStateData(PseudoStates state, bool negate) { }

	}

	private static Dictionary<String, PseudoStateData> s_PseudoStates; //Field offset: 0x0
	private static readonly List<StyleSelectorPart> s_HashList; //Field offset: 0x8
	public Hashes ancestorHashes; //Field offset: 0x10
	[SerializeField]
	private int m_Specificity; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private StyleRule <rule>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StyleSelector[] m_Selectors; //Field offset: 0x30
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int ruleIndex; //Field offset: 0x38
	internal StyleComplexSelector nextInTable; //Field offset: 0x40
	internal int orderInStyleSheet; //Field offset: 0x48

	public bool isSimple
	{
		 get { } //Length: 20
	}

	public internal StyleRule rule
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 13
	}

	public internal StyleSelector[] selectors
	{
		 get { } //Length: 5
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 13
	}

	public internal int specificity
	{
		 get { } //Length: 4
		internal set { } //Length: 4
	}

	private static StyleComplexSelector() { }

	internal StyleComplexSelector() { }

	internal void CachePseudoStateMasks(StyleSheet styleSheet) { }

	internal void CalculateHashes() { }

	public bool get_isSimple() { }

	[CompilerGenerated]
	public StyleRule get_rule() { }

	public StyleSelector[] get_selectors() { }

	public int get_specificity() { }

	[CompilerGenerated]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_rule(StyleRule value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_selectors(StyleSelector[] value) { }

	internal void set_specificity(int value) { }

	private static int StyleSelectorPartCompare(StyleSelectorPart x, StyleSelectorPart y) { }

	public virtual string ToString() { }

}

