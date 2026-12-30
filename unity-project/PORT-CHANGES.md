# Port changes

Everything under `Assets/Scripts/Assembly-CSharp/` is a translation of the original game. This file lists only what the
Windows port added or changed beyond that translation. Mirror of the "Registro de scripts do port" in PLANO.md.

Code markers: `// Port-only:` (PC change), `// shortcut:` (known limit), `PORTDEBUG-TEMP` (test hooks; all removed in v1.2).
Test column: ✅ tested in game · ⚠️ not tested.

## New port scripts (Assets/Scripts/Port/)
| Script | What it does | Batch | Test |
|---|---|---|---|
| PortPointer | Single pointer (mouse + injected test taps) read by InputHelper on PC. | 4 | ✅ |
| PortKeyMove | WASD and arrow keys move Robin in the city. | 4b | ✅ |
| PortInputLog | Mouse/touch log (only with -portdebug). | 4b | ✅ |
| PortCulture | Forces invariant culture when reading data (decimal comma broke on non-English Windows). | 3 | ✅ |
| PortDebugDump | Diagnostic dump (debug only). | 5 | ✅ |
| PortFlags | -skipintro, -portdebug and TeenyTitans_Data/debug.txt; hides DebugToggleBtn/DebugToggle outside debug. | 9/10 | ✅ |
| PortDisplaySettings | Display screen (orientation, window/fullscreen, resolution, 9 languages); reloads the scene on orientation change; re-anchors the HUD on resize; releases the cursor clip (Windows only, `#if UNITY_STANDALONE_WIN`) when leaving fullscreen. | 9/10 | ✅ |
| PortWiden | Extends phone-width backgrounds (pause, dialogue, reveal, VICTORY). | 9 | ✅ |

## Original scripts with port changes
| Script | What changed | Batch | Test |
|---|---|---|---|
| InputHelper, AwardsView, CharacterView, CombineScreen, PageController2, TofuBubble | Read PortPointer instead of Input.touches. | 4–8 | ✅ |
| CameraPinchZoomer | Mouse wheel does the pinch zoom. | 5 | ✅ |
| CityCharacter | Wheel zoom before the first tap; tap NaN errors. | 5/9 | ✅ |
| SwipeManager | dpi 0 on desktop. | 4 | ✅ |
| SaveUtility | Saves in Documents\Teeny Titans\saves; -savedir for tests; copies the old save. | 8.2 | ✅ |
| InitController | Development shortcut straight to the city (-skipintro). | 3 | ✅ |
| Language | Setup's starting language (TeenyTitans_Data/lang.txt) replaces the system language. | 10 | ⚠️ |
| DebugEditorOnly | Keeps debug objects with -portdebug. | 5/10 | ✅ |
| GFAudioManager | Music volume stuck at 0 by a saved fade. | 8 | ✅ |
| DOTweenAudioShortcuts | AudioSource DOFade missing from the newer DOTween. | 8 | ✅ |
| LocalizedText, TMP_Text | SDF shader without _FaceTex; "\n" in language files becomes a line break. | 3 | ✅ |
| Resources/languages/<LANG>_MENUS,GUI.txt (9 languages) | PORT_* keys for the card and display screen at the end of the file. | 10 | ✅ |
| ShopController, ShopFigureReveal | Text material per font; 16:9 purple reveal background. | 6–9 | ✅ |
| TitleScreenController | Display card in the MENU (label from key PORT_DISPLAY). | 9/10 | ✅ |
| PauseScreen | Close (save and quit) button; gear in battle and city; display screen inside pause; two rows in portrait. | 9 | ✅ |
| LoadingScreenCover | Still copies on the sides; exit slides fully off screen. | 9 | ✅ |
| BattleController, CityController, VictoryScreen | Pause and VICTORY band/dim in 16:9. | 9 | ✅ |
| BattleCamera | Split-screen divider for 16:9. | 8 | ✅ |
| TournamentController, TitanTowerController | 16:9 template (FitVisible + background covering the width). | 8.2/9 | ✅ |
| ChallengeController, ChallengeModeManager, ChallengeModeBattleRandomizor, ChallengeModePreBattle | Justice League: Awake order, helpers instead of repeated blocks, 16:9 roulette. | 9 | ✅ |
| PreBattleController | Names slide out in 16:9 too. | 9 | ✅ |
| DialogueTree, CityGlint, CityNPC | DialogueTree.IsOpen blocks a second interaction. | 9 | ✅ |
| AbilityButtonShinyEffect, PlayerAI, TutorialHands | Compile/access fixes that IL2CPP ignored. | 8 | ✅ |
| Portrait | Lock badge points to the right sprite. | 8 | ✅ |
| PageController, PageControllerModChip, TheLibrary | Helpers instead of repeated blocks from the binary. | 7 | ✅ |
| Landmark | Skips the missing gui_citynotifiers_robinhead_tail. | 9 | ✅ |
| Math3d | LineLineIntersection translated from the binary (was a stub returning zero): off-screen LandmarkIcons (manual map waypoint, Robin arrow) snapped to the bottom-left corner. | 10 | ✅ E2/E5 |
| SilkieCheatSheet | Init/Refresh/ResetObject translated (were empty): the cheat-sheet bubble shows the figure, its class icon and the five other classes instead of the prefab placeholders. | 10 | ✅ E9 |
| RankUpAbilityButton | Init/Refresh translated (were empty): each Silkie rank-up medal shows its own ability icon and backing (agent C). | 10 | ✅ |
| TapWaypointIndicator | Translated (was empty): the tap marker sits on the target node, plays its outro and returns to the pool (agent C). | 10 | ⚠️ |
| LandmarkIcon | Screen size re-read when the window changes (the original cached the first size). | 10 | ⚠️ |
| AbilityScript_MultiHit | Small hits skip a team-buff (TeamStatBuff) shiny effect, as the binary does. | 10 | ⚠️ |
| DayNightCard | 16:9 day/night card: art edge strips mirrored to the sides, no stretching. | 10 | ✅ |

## Assets and data (not scripts)
| File | What changed | Batch | Test |
|---|---|---|---|
| Assets/PortAssets/game-icon.png + Editor/PortBuild.cs | Game icon on the exe, taskbar and window; short black splash (Unity Personal). | 10 | ✅ |
| Scenes/Working/PreBattle.unity | TeamBonusStatGroup m_IsActive 0→1 (team bonus). | 9 | ✅ |
| 7 animation clips | Curves material.path_0x… → material._Color.r/g/b/a. | 9 | ✅ |
| Resources/languages/PT_NPCS,FIGS.txt | Swapped names (ROSE WILSON / ASA NOTURNA). | 9 | ✅ |
| Shaders | Rewritten by deduction (scripts/write_shaders.py, write_tmp_shaders.py). | 3–5 | ⚠️ |
| Textures | Mipmaps and import (scripts/fix_texture_import.py). | 5 | ✅ |
| ChallengeModePreBattle | Start: a JLA pre-battle reloaded by an orientation flip after the roulette picked its mode keeps that mode and shows the mode button again (Surprise Squad is dealt again, since PreBattleController.Start clears the team). | 10 | ✅ |
| TournamentController, PortDisplaySettings | An orientation-flip reload of the Tournament scene resumes the current round (PortResumeAfterFlip, flag portReloadedByFlip) instead of replaying BattleController.battleResult in PlayReturn (NRE before the first battle; stale result would redo a round). | 10 | ✅ |
| PortDisplaySettings, InitController, CityController, ChallengeController | FPS limit on the Display screen (monitor/VSync, 30, 60, 120, 144, only up to the monitor's rate; PORT_FPS_MONITOR text in 9 languages; saved as PlayerPrefs PortFps). The three scenes' fixed `Application.targetFrameRate = 60` now call PortDisplaySettings.ApplyFps: a cap the monitor's rate divides uses VSync every n-th refresh, others VSync off + targetFrameRate. | v1.1 | ✅ |
| PortDataFixes | The port's scene/prefab data edits applied in code (sceneLoaded + the pooled LoadingScreenCover/NewFigureRevealScreen prefabs), because the quick install keeps the APK's scenes: loading cover fits the height (widescreen copies, not zoomed); battle leftover AbilityInfoBox off (white arrow); battle dims, level-up backdrop and touch blockers wide; figure reveal and cinema bars wide; values of the tested APK version for PreBattle TeamBonusStatGroup, Titan Tower ClassFilter, city title card and debug tourney buttons. Checked by a runtime dump of every object in the 7 scenes and 7 prefabs: converted = Unity build except material names and one city glint reward list. | v1.1 | ✅ |
| TournamentController | A flip during the victory screen replays it without paying twice: portMissionCounted and portRewardsGiven (reset in PlayTournamentIntro) skip the mission count and figures already given. | 10 | ⚠️ compiles, not played |
| AnimatedMaterial, BaseHider, Clamp, NewFigureIndicator, CameraSort, LoaderRing, DontDestroy, RetroBob | Port-only: empty export bodies translated from decompiled-clean (BaseHider reads hits[0].normal; Clamp uses the decompile's (0,0,z) hide). |
| ClassChart, ClassFilter, LocalizedObjToText, SnowFlakeParticles, Player.HasItemOfType<T> | Port-only: bodies translated; ClassFilter getter/event were stubs; HasItemOfType<T> forwards to the Type overload. |
| BattleCharacterOffsets, DistrictBounds | Port-only: property getters/setters returned default; now return/set the backing fields; diagonal = Distance(min,max). |
| FlashSaleBoostPickup, FlashSaleTicketPickup, FlashSaleSetupObj, FlashSaleSettings | Port-only: bodies translated; boost patrol step guards a backwards loop from index -1. |
| TutorialBase, Tutorial_TitanTower_ModChip/Enhancement, Tutorial_City_EnhancementUnlocked/FirstModChip/SquadFull, Tutorial_Shop_FirstModChip/SquadFull, Tutorial_Battle_CastAbility | The 9 tip pop-ups translated from decompiled-clean (export left stubs); LockCity/UnlockCity/DialogueActive helpers added to TutorialBase (inlined in the binary); Port-only: Enhancement re-enables the tower exitButton at the end. | v1.2 | see PLANO v1.2 |
| PortDisplaySettings, TutorialBase, Tutorial_Battle_CastAbility | Port-only: fifth Display row "Tips: on/off" (PlayerPrefs PortTips, default on, saved by Apply; PORT_TIPS_ON/OFF in 9 languages). Off only stops tips from starting (TutorialBase.Start, CastAbility.Start); they are not marked as seen. The main tutorial is not affected. | v1.2 | see PLANO v1.2 |
| GameLinkMenu, ParentalControl | Port-only: Game Link on PC: figures always shown; a tap writes Documents\Teeny Titans\gamelink.txt (hooded_hood, plus mr_chibi with UID 81; under -savedir the save folder's parent) and shows PORT_GAMELINK_SAVED (9 languages); "get the app" moved below the figures and opens the GitHub page. ParentalControl.Show translated (opens Game Link directly, as the shipped game; the age-gate quiz is never shown). | v1.2 | see PLANO v1.2 |
| TutorialManager (_ShowHeader) | Port-only: removes the previous header first; the tips call ShowHeader twice in a row and the first header stayed on screen. | v1.2 | see PLANO v1.2 |
| TitleScreenController (ShowGameSettingsMenu) | Port-only: shows MoreSettingsObjectGroup/GameLinkBtn under Reset data (the shipped scene keeps it hidden, so Game Link was unreachable). | v1.2 | see PLANO v1.2 |
| Language (Get), language files | Port-only: the game shipped the 6 GAMELINK* texts empty except in English; an empty GAMELINK* entry falls back to PORT_GAMELINK* (added in the 8 other languages). | v1.2 | ✅ (PT) |
| GameLinkPopupDialog (Show) | Port-only: the exported prefab lost this component (missing script), so every popup threw a NullReferenceException (Game Link, Mr. Chibi reward); Show re-adds it and wires the fields by child name. | v1.2 | ✅ |
| TitleScreenController (ShowGameLinkMenu), GameLinkMenu (Refresh) | Port-only: activates the GameLinkMenu object (inactive in the scene); shrinks the logo and get-app button so they do not overlap, widens the instructions box (100x100 wrapped one word per line). | v1.2 | ✅ |
| TutorialBase (Start) | Port-only: waits for TitleScreenClosed before reading the Tips box (the city loads under the title screen, so tips queued there ignored "off" set on the title screen). | v1.2 | ✅ |
| Tutorial_Shop_SquadFull (RunTutorial) | Port-only: waits 0.25 s for the receipt to slide in before placing the popup (it was placed below the screen). | v1.2 | ✅ |
| TutorialManager (Start), GameLinkPopupDialog (PortRebuild) | Port-only: PortWiden on the tips' black fade and the popup tint (both were phone-width in landscape). | v1.2 | ✅ |
| KO/FR/IT_MENUS,GUI.txt | PORT_GAMELINK_BUTTON_GETTHEAPP: KO "게임 받기" (the font has no 앱); FR/IT apostrophes as &#39; (l'app, l'écran). | v1.2 | ✅ |
| (36 scripts, Port/PortSceneDump removed, scripts/l1-run.sh removed) | v1.2: all PORTDEBUG-TEMP test hooks (PORT_* env vars, fake mouse wheel, FPS log, scene dump) removed; the original conditions they wrapped are restored as in decompiled-clean. | v1.2 | see PLANO v1.2 |
| MissionFlag (Awake) | Shop scene only: the mission flag is moved from layer UI3 (drawn only by the 3D shop camera) to UI, the description starts hidden and the single-collect 'Number'/'figs_text' are destroyed as in the city scene, so a mission purchase shows the whole flag instead of a loose "Compra" + "2" (10.0a). All its renderers also go to sorting layer "Text": the shop copy left the CollectSingle titles ("Compra") on Default under a "Text" backing, so the backing hid them. | 10 | ✅ |
| BonusDropSettings, ParticleSystemExtension, RendererExtensions, TempDialogueButton, ConversationItem | v1.2 stub sweep (scripts/find_stubs.py): bodies translated from decompiled-clean (were empty/default): blue-fire tier, particle emission on/off/rate, renderer-visible-from-camera test, city dialogue buttons grey out and stop taking taps (TempDialogueButton: helper SetLook is Port-only, the original inlines it 3 times; `_isEnabled` starts true as in the original ctor), ConversationItem.type/ctor. | v1.2 | ✅ dialogue Enable path; ⚠️ rest |
