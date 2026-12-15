namespace Game.Global.Cinematic;

public class IntroCinematicModel
{
	internal enum StartGameStates : int
	{
		WaitingToStart = 0,
		Start = 1,
		WhatIsYourNameAnimation = 2,
		SelectNickName = 3,
		Customization = 4,
		FinishCustomizationAnimation = 5,
		Prison = 6,
	}

	[CompilerGenerated]
	private StartGameStates <State>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsPlaying>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsCinematicCameraActive>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private bool <IsBattleReadyRequested>k__BackingField; //Field offset: 0x16
	private readonly Dictionary<GameObject, Boolean> _gameObjectsToToggleVisibility; //Field offset: 0x18
	private bool _areGameObjectsVisible; //Field offset: 0x20

	public bool AreGameObjectsVisible
	{
		 get { } //Length: 5
		 set { } //Length: 341
	}

	public bool IsBattleReadyRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsCinematicCameraActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsPlaying
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public StartGameStates State
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntroCinematicModel() { }

	public bool get_AreGameObjectsVisible() { }

	[CompilerGenerated]
	public bool get_IsBattleReadyRequested() { }

	[CompilerGenerated]
	public bool get_IsCinematicCameraActive() { }

	[CompilerGenerated]
	public bool get_IsPlaying() { }

	[CompilerGenerated]
	public StartGameStates get_State() { }

	public void RegisterGameObject(GameObject gameObject) { }

	public void set_AreGameObjectsVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsBattleReadyRequested(bool value) { }

	[CompilerGenerated]
	public void set_IsCinematicCameraActive(bool value) { }

	[CompilerGenerated]
	public void set_IsPlaying(bool value) { }

	[CompilerGenerated]
	public void set_State(StartGameStates value) { }

	public void UnregisterGameObject(GameObject gameObject) { }

}

