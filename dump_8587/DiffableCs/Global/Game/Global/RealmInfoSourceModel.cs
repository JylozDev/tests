namespace Game.Global;

public class RealmInfoSourceModel : IRealmInfoSourceModel
{
	private bool _isRealmInfoChangedTick; //Field offset: 0x10
	[CompilerGenerated]
	private RealmInfoSource <_changedSources>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private RealmInfoSource <_sources>k__BackingField; //Field offset: 0x12

	private RealmInfoSource _changedSources
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private RealmInfoSource _sources
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[Obsolete("For cheatManager manager only! Use IsReady and IsChanged methods instead.")]
	public override RealmInfoSource Sources
	{
		 get { } //Length: 5
	}

	public RealmInfoSourceModel() { }

	[CompilerGenerated]
	private RealmInfoSource get__changedSources() { }

	[CompilerGenerated]
	private RealmInfoSource get__sources() { }

	public override RealmInfoSource get_Sources() { }

	public override bool IsChanged(RealmInfoSource source) { }

	public override bool IsReady(RealmInfoSource source) { }

	[CompilerGenerated]
	private void set__changedSources(RealmInfoSource value) { }

	[CompilerGenerated]
	private void set__sources(RealmInfoSource value) { }

	public void UpdateState(bool isRealmInfoChangedTick, RealmInfoSource sources = 0, RealmInfoSource changedSources = 0) { }

}

