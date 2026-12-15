namespace Game.Rendering.OutZones;

public static class OutZonesStencilViewHolder
{
	private static readonly List<OutZonesStencilView> _stencilViews; //Field offset: 0x0
	private static bool _isStancilEnabled; //Field offset: 0x8

	private static OutZonesStencilViewHolder() { }

	public static void Add(OutZonesStencilView outZonesStencilView) { }

	public static void Remove(OutZonesStencilView outZonesStencilView) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Reset() { }

	public static void UpdateStencilState(bool isStencilEnabled) { }

}

