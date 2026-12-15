namespace Game.Battle.Entities.BattleCharacter.Equipment;

public class CharacterSelectedUseItemViewUpdater : LODUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public CharacterSelectedUseItemViewUpdater <>4__this; //Field offset: 0x10
		public IDisposableContent<CharacterUsableItemView> viewContent; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <InnerUpdate>b__0() { }

	}

	private readonly UsableItemViewDescriptions _usableItemViewDescriptions; //Field offset: 0x18
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x20
	private readonly BattleCharacterEntityView _entityView; //Field offset: 0x28
	private readonly CharacterClientModel _clientModel; //Field offset: 0x30
	private readonly Event _soundEvent; //Field offset: 0x38
	private readonly CompositeSharedMaterialsProvider _materialsProvider; //Field offset: 0x40
	private readonly SelectedItemModel _selectedItem; //Field offset: 0x48
	private IUpdater _updater; //Field offset: 0x50
	private UsableItemDescription _oldItem; //Field offset: 0x58
	private IRegisterDisposable _disposable; //Field offset: 0x60

	public CharacterSelectedUseItemViewUpdater(UsableItemViewDescriptions usableItemViewDescriptions, BattleCharacterModel serverModel, BattleCharacterEntityView entityView, IRegisterDisposable characterDisposable, CharacterClientModel clientModel, Event soundEvent, CompositeSharedMaterialsProvider materialsProvider) { }

	private void Dispose() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

