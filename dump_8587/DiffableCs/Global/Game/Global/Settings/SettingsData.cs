namespace Game.Global.Settings;

public class SettingsData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <SoundOutputDevice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <SoundVolume>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <GameMusicVolume>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<SettingsQualityDescription> <SettingsQuality>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <LocaleSettings>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<SoundLocalizationDescription> <SoundLocalization>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <KeyMarker3DInHudSettings>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <RadioVolume>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <VoicesVolume>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <EffectsVolume>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <KeepAudioPlayingOnFocusLoss>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <SensitivityVolume>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <SensitivityAimVolume>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HoldSprint>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HoldAim>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <UseAutoRepeat>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HoldCrouch>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <InvertMouseY>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <CloseInfoDialogOnCameraMove>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <HelicopterInputSetting>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <SoundIndications>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<AntialiasingDescription> <AntiAliasingModeIdSetting>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <RenderScaleSetting>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<ShadowQualityPresetDescription> <CastShadowsSetting>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AdditionalLightsSetting>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AdditionalCastShadowsSetting>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PostProcessingSetting>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <VSyncSetting>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <FrameRateSetting>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <DepthOfField>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <LODBiasSetting>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <LODCrossFade>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HDRSetting>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HbaoSetting>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<GrassQualityPresetDescription> <GrassSetting>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<GrassVisibleDistanceDescription> <GrassVisibleDistanceFactorSetting>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<WaterQualityPresetDescription> <WaterSetting>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ScreenSpaceReflectionSetting>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoExposureSetting>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <MotionBlurSetting>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <UIBlurSetting>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveData<RenderersCullingPresetDescription> <RenderersCullingPreset>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <AnisotropicFiltering>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StreamingMipmapsMemoryBudget>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <GlobalTextureMipmapLimit>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <FullScreen>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Resolution>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <GeneralChatDuplicationOption>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <SystemDuplication>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ClanDuplication>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PartyDuplication>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BattleDuplication>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BadWordFilter>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ShowMiniChat>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PlaySoundWhenNewMessageArrived>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ShowHudNotificationWhenNewMessageArrived>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerModeSettings>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StreamerSoftware>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <StreamerSoftwareIp>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <StreamerSoftwarePort>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <StreamerSoftwareSecret>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <StreamerSoftwareSourceName>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerBlockRealmMap>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerBlockBattleMap>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerBlockClan>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerBlockSwitchRealm>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <StreamerBlockLandOwnership>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <VoiceChatMode>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <VoiceChatOutputVolume>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <VoiceChatInputVolume>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <VoiceChatInputDevice>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <VoiceChatEchoCancellation>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <VoiceChatNoiseSuppression>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <VoiceChatAutoGain>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoApplyEnterToLocationInvite>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoApplyBecomeRobberInvite>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoApplyPoliceReinforcementInvite>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <PrivateChatAvailable>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <FriendRequests>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <InvitationsToTheGroup>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <InvitationsToTheClan>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ShowKillLogs>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <PerformanceInfoSettings>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PerformanceInfoFps>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PerformanceInfoPing>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PerformanceInfoPacketLoss>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PerformanceNetStats>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <PerformanceNetGraph>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <TutorialInfoHints>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <TutorialPresentationDialog>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AimAssistEnabled>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BattleAssistanceLawless>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoFireEnabled>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AutoAimEnabled>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Controls>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <VehicleAimPointEnabled>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <AimPointKickEnabled>k__BackingField; //Field offset: 0x320

	public IPrimitiveData<Boolean> AdditionalCastShadowsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AdditionalLightsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AimAssistEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AimPointKickEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> AnisotropicFiltering
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<AntialiasingDescription> AntiAliasingModeIdSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoAimEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoApplyBecomeRobberInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoApplyEnterToLocationInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoApplyPoliceReinforcementInvite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoExposureSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> AutoFireEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> BadWordFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> BattleAssistanceLawless
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> BattleDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ShadowQualityPresetDescription> CastShadowsSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ClanDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> CloseInfoDialogOnCameraMove
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> Controls
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> DepthOfField
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> EffectsVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> FrameRateSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> FriendRequests
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> FullScreen
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> GameMusicVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> GeneralChatDuplicationOption
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> GlobalTextureMipmapLimit
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<GrassQualityPresetDescription> GrassSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<GrassVisibleDistanceDescription> GrassVisibleDistanceFactorSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HbaoSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HDRSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> HelicopterInputSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HoldAim
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HoldCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HoldSprint
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> InvertMouseY
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> InvitationsToTheClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> InvitationsToTheGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> KeepAudioPlayingOnFocusLoss
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> KeyMarker3DInHudSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> LocaleSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> LODBiasSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> LODCrossFade
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> MotionBlurSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PartyDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PerformanceInfoFps
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PerformanceInfoPacketLoss
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PerformanceInfoPing
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> PerformanceInfoSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PerformanceNetGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PerformanceNetStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PlaySoundWhenNewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> PostProcessingSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> PrivateChatAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> RadioVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RenderersCullingPresetDescription> RenderersCullingPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> RenderScaleSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> Resolution
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ScreenSpaceReflectionSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> SensitivityAimVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> SensitivityVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<SettingsQualityDescription> SettingsQuality
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> ShowHudNotificationWhenNewMessageArrived
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ShowKillLogs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ShowMiniChat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> SoundIndications
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<SoundLocalizationDescription> SoundLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> SoundOutputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> SoundVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> StreamerBlockBattleMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> StreamerBlockClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> StreamerBlockLandOwnership
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> StreamerBlockRealmMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> StreamerBlockSwitchRealm
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> StreamerModeSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> StreamerSoftware
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> StreamerSoftwareIp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> StreamerSoftwarePort
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> StreamerSoftwareSecret
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> StreamerSoftwareSourceName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> StreamingMipmapsMemoryBudget
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> SystemDuplication
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> TutorialInfoHints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> TutorialPresentationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> UIBlurSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> UseAutoRepeat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> VehicleAimPointEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> VoiceChatAutoGain
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> VoiceChatEchoCancellation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<String> VoiceChatInputDevice
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> VoiceChatInputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> VoiceChatMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> VoiceChatNoiseSuppression
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> VoiceChatOutputVolume
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> VoicesVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> VSyncSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<WaterQualityPresetDescription> WaterSetting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SettingsData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AdditionalCastShadowsSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AdditionalLightsSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AimAssistEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AimPointKickEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_AnisotropicFiltering() { }

	[CompilerGenerated]
	public IPrimitiveData<AntialiasingDescription> get_AntiAliasingModeIdSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoAimEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoApplyBecomeRobberInvite() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoApplyEnterToLocationInvite() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoApplyPoliceReinforcementInvite() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoExposureSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_AutoFireEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BadWordFilter() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BattleAssistanceLawless() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BattleDuplication() { }

	[CompilerGenerated]
	public IPrimitiveData<ShadowQualityPresetDescription> get_CastShadowsSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ClanDuplication() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_CloseInfoDialogOnCameraMove() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Controls() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_DepthOfField() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_EffectsVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_FrameRateSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_FriendRequests() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_FullScreen() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_GameMusicVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_GeneralChatDuplicationOption() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_GlobalTextureMipmapLimit() { }

	[CompilerGenerated]
	public IPrimitiveData<GrassQualityPresetDescription> get_GrassSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<GrassVisibleDistanceDescription> get_GrassVisibleDistanceFactorSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HbaoSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HDRSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_HelicopterInputSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HoldAim() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HoldCrouch() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HoldSprint() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_InvertMouseY() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_InvitationsToTheClan() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_InvitationsToTheGroup() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_KeepAudioPlayingOnFocusLoss() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_KeyMarker3DInHudSettings() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_LocaleSettings() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_LODBiasSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_LODCrossFade() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_MotionBlurSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PartyDuplication() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PerformanceInfoFps() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PerformanceInfoPacketLoss() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PerformanceInfoPing() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_PerformanceInfoSettings() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PerformanceNetGraph() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PerformanceNetStats() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PlaySoundWhenNewMessageArrived() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_PostProcessingSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_PrivateChatAvailable() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_RadioVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<RenderersCullingPresetDescription> get_RenderersCullingPreset() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_RenderScaleSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Resolution() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ScreenSpaceReflectionSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_SensitivityAimVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_SensitivityVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<SettingsQualityDescription> get_SettingsQuality() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ShowHudNotificationWhenNewMessageArrived() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ShowKillLogs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ShowMiniChat() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_SoundIndications() { }

	[CompilerGenerated]
	public IPrimitiveData<SoundLocalizationDescription> get_SoundLocalization() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_SoundOutputDevice() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_SoundVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerBlockBattleMap() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerBlockClan() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerBlockLandOwnership() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerBlockRealmMap() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerBlockSwitchRealm() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_StreamerModeSettings() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StreamerSoftware() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_StreamerSoftwareIp() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_StreamerSoftwarePort() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_StreamerSoftwareSecret() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_StreamerSoftwareSourceName() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StreamingMipmapsMemoryBudget() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_SystemDuplication() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_TutorialInfoHints() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_TutorialPresentationDialog() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_UIBlurSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_UseAutoRepeat() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_VehicleAimPointEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_VoiceChatAutoGain() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_VoiceChatEchoCancellation() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_VoiceChatInputDevice() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_VoiceChatInputVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_VoiceChatMode() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_VoiceChatNoiseSuppression() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_VoiceChatOutputVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_VoicesVolume() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_VSyncSetting() { }

	[CompilerGenerated]
	public IPrimitiveData<WaterQualityPresetDescription> get_WaterSetting() { }

}

