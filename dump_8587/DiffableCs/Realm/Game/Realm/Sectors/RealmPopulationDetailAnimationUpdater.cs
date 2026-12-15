namespace Game.Realm.Sectors;

public class RealmPopulationDetailAnimationUpdater : IUpdater
{
	private static int _BaseColor; //Field offset: 0x0
	private readonly RealmDetailModel _detailModel; //Field offset: 0x10
	private readonly Material _defaultPopulationMaterial; //Field offset: 0x18
	private readonly Material _selfPopulationMaterial; //Field offset: 0x20
	private readonly AnimationCurve _detailAlphaAnimation; //Field offset: 0x28
	private readonly RealmGridView _realmSectorsView; //Field offset: 0x30
	private readonly float _maxProgress; //Field offset: 0x38
	private float _progress; //Field offset: 0x3C
	private Color _selfPopulationColor; //Field offset: 0x40
	private Color _defaultPopulationColor; //Field offset: 0x50

	private static RealmPopulationDetailAnimationUpdater() { }

	public RealmPopulationDetailAnimationUpdater(RealmDetailModel detailModel, Material defaultPopulationMaterial, Material selfPopulationMaterial, AnimationCurve detailAlphaAnimation, RealmGridView realmSectorsView) { }

	private void SetByProgress(float progress) { }

	public override void Update() { }

}

