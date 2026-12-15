namespace Game.Battle.Entities.BreakableEffect;

[CreateAssetMenu(fileName = "BreakableEffectDescriptions", menuName = "ScriptableObjects/BreakableEffects/BreakableEffectDescriptions")]
public class BreakableEffectViewDescriptions : ScriptableObject, IEnumerable<BreakableEffectViewDescription>, IEnumerable
{
	[SerializeField]
	private List<BreakableEffectViewDescription> _list; //Field offset: 0x18

	public BreakableEffectViewDescriptions() { }

	public override IEnumerator<BreakableEffectViewDescription> GetEnumerator() { }

	public void Set(BreakableEffectViewDescription[] list) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

