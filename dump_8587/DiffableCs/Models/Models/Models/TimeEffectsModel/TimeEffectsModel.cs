namespace Models.Models.TimeEffectsModel;

[DefaultMember("Item")]
public class TimeEffectsModel : ITimeEffectsModel, IEnumerable<TimeEffectModel>, IEnumerable
{
	private class TimeEffectComparer : Comparer<TimeEffectModel>
	{

		public TimeEffectComparer() { }

		public virtual int Compare(TimeEffectModel first, TimeEffectModel second) { }

	}

	private readonly Dictionary<TimeEffectTypeDescription, TimeEffectModel> _models; //Field offset: 0x10
	private readonly SortedSet<TimeEffectModel> _activeEffects; //Field offset: 0x18

	public override bool HasActiveEffects
	{
		 get { } //Length: 74
	}

	public override TimeEffectModel Item
	{
		 get { } //Length: 83
	}

	public TimeEffectsModel(ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> data) { }

	public override bool get_HasActiveEffects() { }

	public override TimeEffectModel get_Item(TimeEffectTypeDescription description) { }

	public override IEnumerator<TimeEffectModel> GetEnumerator() { }

	public override void Start(TimeEffectDescription effect, long now) { }

	public override void Stop(TimeEffectModel model) { }

	public override void StopAll() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override void Tick(TimeEffectModel model) { }

	public override bool TryGetNearestActiveEffect(out TimeEffectModel model) { }

}

