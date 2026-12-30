# Changelog

## 0.25.1 [Alpha] - 2026-12-31
### Hotfix
- Fix compat with the mod Lategame Upgrades, thanks Vegalus (issue [#128](https://github.com/Szumi57/LethalInternship/issues/128))

## 0.25.0 [Alpha] - 2026-12-29
### Added 
- **Major change:** Interns no longer despawn when leaving a moon. You now have to wait for them to return to the ship, otherwise they will be left behind and die when the ship takes off.
- You can now bring interns to the Company Building and order them to sell items.
### Changed
- Reworked the UI (again!), with a focus on making commands and their purpose clearer through the use of icons.
- Completely rewritten the navigation system. Interns now attempt to navigate directly to items without scanning the entire map first. This makes navigation faster, but they may start moving before realizing that an item is unreachable.
- Interns now flee from turrets.
- Interns can no longer drown and will stay afloat while swimming.
- Interns can no longer die in quicksand. They will sink only up to their neck.
### Fixed
- Fixed an issue where Butlers would not chase interns.
- Various fixes and improvements to intern movement.

## 0.24.4 [Alpha] - 2026-11-07
### Fixed
- Fix body not trackable for ship teleporter, thanks DravenXD (issue [#121](https://github.com/Szumi57/LethalInternship/issues/121))
- Fix defibrillators from UsualScrap not being able to revive interns, thanks BrunoGoldbergFerro (issue [#123](https://github.com/Szumi57/LethalInternship/issues/123))

## 0.24.3 [Alpha] - 2026-10-05
### Added 
- Added a configuration option to prevent interns from looting landmines (with mods).
### Fixed
- Fixed intern spawning compatibility with mods that resurrect interns.
- Fixed model replacement API issues causing models to pile up on interns when spawning, resurrecting, or respawning.
- Improved compatibility with additional model replacement mods.
- Fixed intern commands being available when interns were too far away.
- Fixed intern list being not interactable when some interns where close but not all of them.
- Fixed gathering points being not settable when interns were too far away.
- Fixed a null reference exception when switching cameras.
- Fixed suit loading issues when using mods suits.
- Fixed a null reference issue with intern voices after an intern died.

## 0.24.2 [Alpha] - 2026-10-01
### Changed
- Default voices are now included in the AssetBundles and loaded automatically when the plugin starts. 
  They are no longer extracted to a folder.
- If you want to use a custom voice pack, you must manually extract it into the plugin folder under Audio/Voices
- Custom voice filenames must follow the category naming convention. The filename must start with one of the following categories:</br>
        AttackingWithGun,</br>
        AttackingWithMelee,</br>
        CantDoCommand,</br>
        Chilling,</br>
        EnteringCruiser,</br>
        FollowingPlayer,</br>
        FoundLoot,</br>
        HasLoot,</br>
        HearsPlayer,</br>
        Hit,</br>
        LosingPlayer,</br>
        Lost,</br>
        LostAndFound,</br>
        NoLoot,</br>
        NowScavenging,</br>
        OrderedToFollow,</br>
        OrderedToGoThere,</br>
        OrderedToStay,</br>
        RunningFromMonster,</br>
        Sinking,</br>
        SteppedOnTrap,</br>
        Thinking,</br>
        Waiting,</br></br>
For example: </br>
 Chilling_1.ogg, </br>
 Attacking_with_gun_46.ogg</br>

The underscore (_) is not taken into account when matching the category name.
### Hotfix
- Fix taking the same damage as interns, thanks DravenXD (issue [#115](https://github.com/Szumi57/LethalInternship/issues/115))
- Fix removing gathering point when placed, thanks DravenXD (issue [#114](https://github.com/Szumi57/LethalInternship/issues/114))
- Fix giving interns some non valid items, like post-it or user manual.

## 0.24.1 [Alpha] - 2026-09-26
### Hotfix
- Fix some base game patches to be compatible with more mods, thanks DravenXD (issue [#112](https://github.com/Szumi57/LethalInternship/issues/112))

## 0.24.0 [Alpha] - 2026-09-22
### Added
- Added a rewritten intern command system with many new commands for movement, item management, combat, scavenging, waiting and returning to the ship.
- Added gathering points and related intern commands.
- Added a new highlight system for outlining interns, enemies and interactable objects.
- Added two intern menus: a global menu for managing all interns and individual menus dedicated to each intern.
- Added new intern information and feedback, including objectives, status information and contextual command feedback.
- Added new item interactions, including using items and swapping weapons.
- Added controller support for the intern interface.
- Added new configuration options, including the maximum distance at which interns can hear commands outside.
- Added a new terminal command to recall all interns to the ship.
### Changed
- Completely redesigned the intern command interface and navigation.
- Reworked intern targeting and world indicators, with improved visibility and feedback.
- Added camera focus when selecting an intern or target.
- Reworked intern pathfinding using Dijkstra and optimized its memory allocations.
### Fixed
- Fixed intern tooltip messages overwriting messages from the base game.

## 0.23.1 [Alpha] - 2026-01-06
Happy new year ! Some bugfixes for the first update of 2026 !

### Fixed
- Fix compat with Advanced features, the notes at the end of round just ignore interns now.
- Fix saving weapons held by interns at the end of moon not loading with reloading game.
- Disabled zap gun as weapon cuz there's no implementation for using it for now.
- Fix LateGameUpgrade conflict with knife and shovel patches, thanks to Miserable Pile Of Secrets and Superschaefer on Discord.
- Experimental fix for interns with too many weapons to hold and some are broken/disabled/bugged.

## 0.23.0 [Alpha] - 2025-12-18
### Added
- Interns can take multiple items now :
	- Added config for number of items an intern can hold, default 1, max 10.
	- They can only take one "two handed" item like players (Engine, large axle, bottles, etc...).
- Interns can now hold weapons not as scrap but as "weapon", they do not drop it in the ship :
	- Added config for using/holding weapons for interns, default to true, if false, weapons are used like regular items to scavenge.
	- The weapon is held on the back of the intern.
	- Weapons held as weapon do not count in the max number of items to hold, ex: they can hold 3(config) items + 1 weapon.
	- Supported weapons : shovel, stop/yield signs, knife, shotgun (infinite ammo).
	- Only one weapon as a weapon at a time, other weapons picked up will behave as scrap.
	- For now the weapon does not disappear with them when going to orbit and they respawn with it on the next moon.
- Interns can now defend themselves and use weapons if they hold one :
	- Only if the "config using weapons" is set to true and they currently hold a weapon.
	- Works only on killable enemies.

## 0.22.4 [Alpha] - 2025-11-18
### Added
- New config : grab or not the apparatus (default to false). Thanks to DHU on discord for reminding me.
### Fixed
- Speculative fix for audio loading when launching the mod.
- Fix flower snake (tulip snake) not clinging on interns.

## 0.22.3 [Alpha] - 2025-11-16
### Added
- New voices ! Start scavenging, wandering with loot, without loot, can't do command, thinking (before scavenging).
- Config for intern speed, default value 0.85, a bit slower than players.
### Fixed
- Fix pathfind of moving target if target outside and intern inside, making the target position static even though it's moving.
- Fix behaviour bug when looking for object in range overriding scanvenging when not supposed to.

## 0.22.2 [Alpha] - 2025-10-19
### Fixed
- Fix for maps with no entrances (wesley moons).
- Fix command go to position still set after respawn.
- Fix regression when giving an order too early after spawn animation.
- Fix some sync state of intern stuffs not working well.

## 0.22.1 [Alpha] - 2025-10-19
### Fixed
- Fix pressing E anywhere getting the forcing the last order to apply.
- Fix giving orders to early while spawning.
- Fix giving orders to unloaded or dead interns.
- Fix ai running while in spawn animation.

## 0.22.0 [Alpha] - 2025-10-19
Hi, for today : big new order added and some fixes.

### Added
New command/order : Go scavenging.</br>
The interns go on their own to find loot to bring home,</br>
but be careful, they become quite exposed to the danger that lies on the moons.</br>
Try to monitor them with a mod like OpenBodyCam, it's quite funny seeing them roaming around !

#### Some details
They bring back the loot to the ship without possibilities to change that for now, next update maybe.</br>
They also can hear you send new command from any distance, which is a bit broken, it is planned to change.</br>

### Fixed
- Lots of refactoring and bug fixing for the pathfinding.
- Fix pathfinding update when new command.
- Can point to anywhere now to send to position.
- Fix old bird/rad mech throwing error when targeting interns.
- Fix radar on the ship still partially working when config for it was on disabled.
- Fix taking management of intern by pressing E (by default) not working for the other player.

### Some thoughts
This new commands makes the interns quite broken, on one hand, but on the other hand they can die </br>
from a lot of sources. I'm thinking of maybe changing the economy system for the interns</br>
(like more/less expensive to buy, or way more expensive to buy/revive but you get 1 free every quota).</br>
</br>
If someone have some ideas, you can share it on discord !

## 0.21.0 [Alpha] - 2025-10-10
Hi, I decided to bump the number to 0.21 with the new v73 update.</br>
Little update : v73 update compat, lots of refactoring for the movement and decision making for intern's pathfind.

### Fixed
- Fix compat with v73 LethalCompany update, specifically Unity update, specifically netcode-patcher update to 4.4.2
- Fix problem when hoarding bug were calming down but intern think it's still a menace.
- Fix GiantKiwi/Sapsucker compat, the interns ignore the eggs now (new config in "Grab the kiwi/sapsucker egg" in section "Behaviour", default to false).
- Fix ModelReplacementAPI needed to be in the plugins loaded or else, TypeLoadException from Unity.
- Compat with LethalEmotesAPI (causing terminal freeze and game unplayable) fixed by ToastedOven, you can use LethalEmotesAPI versions >= 1.17.1

## 0.20.4 [Alpha] - 2025-09-22
Sorry, I needed to revamp the way the interns choose their path on the map, they now should pathfind better.</br>
Not much change for the players, but it took (again) quite some time.

### Fixed
- Fix interns not crouching with players.
- Fix some voices that didn't play : following player, found loot, ordered to go somewhere, ordered to follow.
- Recent known bug : Multiplayer, another player cannot manage intern from another player, but still can grab/release intern to gain control of it.

## 0.20.3 [Alpha] - 2025-08-19
Little update this time with UI rework.</br>
For LethalEmoteAPI, the patch on the mod side cannot activate because of the refactoring of LethalInternship (new dlls).</br>
I don't know how to fix this for now.

### Changed
Modified the UI for the commands, the wheel system was just not good for me.</br>
The new UI is more "blocky". Will be rework again I think.</br>
Added the new buttons for later (deactivated).

### Fixed
- Fixed respawn of interns on a new moon, thanks Tails the Fox on Discord and Sky10rd on GitHub (issue [#88](https://github.com/Szumi57/LethalInternship/issues/88)) 

## 0.20.2 [Alpha] - 2025-07-25
First real update with the UI, it's still quite barebone for now.</br>
Do not hesitate to report bugs on the github or the discord.

### Added
- Commands ! and the menu with it.</br>
Open the menu for all interns with [Z] (configurable).</br>
Or point at one intern and open the menu with [Z] but give command ONLY to him.</br>
3 commands :</br>
 1. Choose a position : the player can choose a location where the intern will go. You can also point at the cruiser or the ship.</br>
 2. Go to the cruiser</br>
 3. Go to the ship</br>
 New commands will be added in the future like autonomous roaming, attack monster, set a gathering loot point...
- New config "Can lose the player", does the intern can lose the player if he goes too far ? default to false.</br>
I set it to false for now (interns can not lose the player) just to see if people like it better this way.

### Fixed
- LethalMin v1.0.16 compat

## 0.20.1 [Alpha] - 2025-07-18
Nothing, a thunderstore upload problem and the new version fixed nothing.

## 0.20.0 [Alpha] - 2025-07-18
Sorry for the wait, I think I needed to take a break...</br>
This update is supposed to add commands with UI to the interns, it's on its way but not ready yet.</br>
The next updates will more frequent and smaller as I just can't make a big one like before, it's too much.</br>
For today it's mostly v72 adaptation and stability fixes. Stay tuned for more to come !

### Changed
Under the hood tho, a lot changed. I separated the C# projects in multiple ones for better integration in Unity, 
so it is to do UI stuff.</br>
I use behaviour trees now for the interns. I needed another way to code the AI as it was getting complicated with the new commands.</br>
A side effect for now is that the interns use of entrances is way more reliable !

### Fixed
- v72 ready.
- Fix server client desync when spawning interns.
- @Crow on discord, I could not reproduce the terminal menu not appearing, hope it was fixed with the v72 adaptation.

## 0.19.8 [Alpha] - 2025-03-09
### Changed
- Not rendering more than 1 held intern for local player (does not work with default model for now, but no performance cost)
### HotFixed
- Fix index out of range exception when too many corpse and intern in FOV to cull.
- Fix grabbing intern with model replacement not updating.

## 0.19.7 [Alpha] - 2025-03-07
### HotFixed
- Fix softlock when leaving moon if an intern died with a model replacement, thanks @MathewKelly on Discord.

## 0.19.6 [Alpha] - 2025-03-05
### HotFixed
- Fix not being able for the player to switch back to vanilla suit after switching to suit with custom model, thanks @DravenXD on GitHub, (issue [#72](https://github.com/Szumi57/LethalInternship/issues/72))
- Fix indexOutOfRange exception and softlock when leaving moon, thanks @MathewKelly on Discord.

## 0.19.5 [Alpha] - 2025-03-04
### Added
- Config option for footstep loudness, suggestion from @dezzyfox55 on GitHub, (issue [#68](https://github.com/Szumi57/LethalInternship/issues/68))
- Lots of optimizations under the hood, the most noticeable, added new config section : Performance</br>
	- "Max animated intern with default model at the same time", this one is not very useful as the default model does not cause lag when updating bones positions. Default 32
	- "Max animated intern with a replacement model at the same time", decide how many of the closest interns are fully visually updated every frame, the interns behind will only have a partial visual update, default to 6
	- "Max number of intern making footstep sound at the same time", decide how many footstep from intern you can hear at the same time, over 10 is not very useful, playing a sound has a cost performance wise, default to 7

### Changed
- Thanks to @MathewKelly, the voice files are now only 16 MB (down from 80).
- Changed the config "Options for automatically switch suit", now it's a boolean, choose if you want your interns to automatically switch to your suit when assigned to you.</br>
If you want the interns to have random suit, it's on the identities config json (see mod main page for info).
- (technical) Publified every class in the dll, so other modders have easier time to patch this mod if wanted/needed.
- Interns have a greater range before losing player.
- Removed config option for intern teleporting and skipping animation when using ladders, they do not use ladders anyway now, maybe a come back later.

### Fixed
- Fix conflict with model that have jaw movement, thanks @DropDaDeuce on GitHub, (issue [#63](https://github.com/Szumi57/LethalInternship/issues/63))
- Fix severe framedrops with some model replacement, conflict with mipa models, thanks @DropDaDeuce on GitHub, (issue [#66](https://github.com/Szumi57/LethalInternship/issues/66))
- Fix a conflict with the page 'status' in terminal with the mode LethalLevelLoader, thanks @KyberCrow on GitHub, (issue [#69](https://github.com/Szumi57/LethalInternship/issues/69))
- Fix model of interns dying still appearing static next to the corpse, thanks @AdamHarney, @Timofey1337png and @NotAVerb on GitHub, (issue [#70](https://github.com/Szumi57/LethalInternship/issues/70), [#56](https://github.com/Szumi57/LethalInternship/issues/56))
- Fix compat with the defibrillator of the mod UsualScrap.
- Fix lag when player is up in the air and the pathfind of interns causes extreme lag, thanks @battleforce404 on GitHub, (issue [#71](https://github.com/Szumi57/LethalInternship/issues/71))
- Fix use of right voice when intern sink to his demise, thanks @MathewKelly.
- Fix intern staying crouched when danger near by and player still crouched.
- Fix dead interns on terminal view on next moon.
- Fix interns scared too much of the spider if she is not hunting.
- Fix name above head not following intern height when using unique models with mods.

## 0.19.4 [Alpha] - 2025-01-07
### Fixed
- Images in thunderstore page readme - 2nd try.

## 0.19.3 [Alpha] - 2025-01-07
### Fixed
- Images in thunderstore page readme.

## 0.19.2 [Alpha] - 2025-01-07
### Changed
- Updated readme with images
### Fixed
- Attempt to fix issues [#60](https://github.com/Szumi57/LethalInternship/issues/60) and [#61](https://github.com/Szumi57/LethalInternship/issues/61) when loading identities from config file fails.</br>
Now the game loads but no identities are loaded, you can still buy default interns with command 'buy #number'. Thanks @sailorcandymilk and @wzb2002 on Github.
- Compatibility with peepers and LethalMin
- Fix method GetRandomSuit sometimes crashing.

## 0.19.1 [Alpha] - 2024-12-30
### Hotadded
- Suit column in status page in the lethalIntership program menu
### Hotfixed
- Fix AI state not being reset when not owning intern or when the intern dies, resulting in strange behaviours, thanks @Mathew Kelly on Discord.
- Fixes for the revive mods not working correctly (revive company, bunkbed revive, zapprilator), thanks @Mathew Kelly on Discord.
- Fix black mesa not working with interns and other small fixes.
### HotStillNeedToFix
- Compat peepers, lethalMin mods
- Again some things not working well with the Bracken/Flowerman

## 2024-12-24 - Voices and road to Beta !
Now that I have a clear view of what is left to add to this mod,</br>
I can say that we are 1 or updates away from beta !</br>
I still need to add orders and configurable option with terminal, for now you can use lethal config for the client only configs.</br>
In beta I won't be adding new stuff (unless some exceptions) and it will be only bug fixing and mod compatibility.

Hope you will like this new update, there's a lot changed under the hood but unfortunately not so much to show...</br>
Expect for the voices of course !!</br>
A big thanks to **Mathew Kelly** and his incredible voice acting, there's more than 700 (!!) voice lines for those little guys.</br>
Chilling with you, following, founding loot, panicking, you name it, there's a voice line for every state of mind !</br>
You may know him as **Dragon-V0942** from [FurAffinity](https://www.furaffinity.net/user/dragon-v0942), and you can find some of his voice acting works on youtube [(Voice acting example)](https://www.youtube.com/watch?v=5LGVz-ONeKE).

For now let's check what's changed !

## 0.19.0 [Alpha] - 2024-12-24 
### Added
- **Voices**</br>
More than 700 voice lines added for every state of the interns. Voices made by **Mathew Kelly**/**Dragon-V0942**</br>
The interns do not talk when a player is talking, and they tend to avoid talking while other interns talk (unless panicking, getting hurt, that kind of stuff).
</br>
After launching the game once you can find the audio folder in Your_profile_folder\BepInEx\plugins\Szumi57-LethalInternship\Szumi57-LethalInternship\Audio\Voices.</br>
From here you can find the voice folder named "Mathew_kelly" and inside, the voice lines organized by state (chilling, entering cruiser, running from monster).</br>
If you want to add you own voices, you will need to respect this tree. Add a new folder next to "Mathew_kelly" with the same sub folders hierarchy.</br>
But be aware if there is an update of this mod, the audio folder gets deleted, so keep a copy of you work (of course).</br>
But how do you link that folder to an intern ? That bring us to the next point :
- **Identities**</br>
The interns have now a name, a suit, a voice, and all that makes his identity.</br>
Identities can be found in a new config file at Your_profile_folder\BepInEx\config\LethalInternship\ConfigIdentitiesDefault.json</br>
If you want to make your own file, name it 'ConfigIdentitiesUser.json' and the default one will be ignored. Details can be found in the default json.</br>
To link the voice folder to the intern, simply change the "VoiceFolder" property in the identity you want.
- **New terminal page : Status**</br>
With this new way of working, interns can be tracked on your terminal with the keywork 'status' (while being in the 'lethalIntership program' page).</br>
You can see the list of all the interns and their status : name, hp, to dropped on moon, dead.</br>
You can buy specific interns by typing 'buy Mathew kelly' for example or quicker : 'bu math'.</br>
If they are dead, they can will be resurrected (only in while the ship is in orbit tho).</br>
If all identities are dead, buying more will make a default intern on the fly.
### More additions
- A spawn animation for interns, the dropship is pretty crammed so when the door opens... well I'll let you find out.
- New configs : volume multiplier, taklativeness, swear words
- New config : randomness of identities when buying them
- New config : maximum animated interns at once (see performance fixes below)
- Noise detection : they can hear you now and try to find you if they are lost while hearing you.
- New logo ! made by... **Mathew Kelly**/**Dragon-V0942** (can this guy ever stop ?)
- Compatibility with reviving mods : 'Revive company', 'Bunkbed revives' and 'Zaprillator', so many ways to revive those little guys.
### Changed
- The interns can follow you in the ship now, but not in orbit (next update maybe).
- Their whole movement got reworked (that took quite a while), they move like monsters now, following ai pathways, not falling in holes. No more ladder animation for the moment though sorry.
- Made the blob monster only doing 5 damage to interns, they are quite dumb when it comes to avoid him, so at least they don't die in 2 hits now.
### Fixed
- Performances fixes, found that the sound of their footstep what quite taxing on the framerate so I fixed that.</br>
Limit the number of animated interns too (see config), thanks @BetaSigmaOmega on Github, issue [#51](https://github.com/Szumi57/LethalInternship/issues/51).
- Fix death by shotgun or knife and grabbing interns corpses bug, thanks @Timofey1337png on GitHub, issue [#56](https://github.com/Szumi57/LethalInternship/issues/56)
- Fixed saving interns already bought but kept the money when reloading. 
- Fixed compat with ImmortalSnail, they fear him now, thanks @AdamHarney on Github, issue [#57](https://github.com/Szumi57/LethalInternship/issues/57).
- Fixed items dropped in ship not getting registred by the host.
- Fix compat with 'Always hear talkies', fix but more like not crashing, it's just not functionnal in intern hands.

## 0.18.3 [Alpha] - 2024-10-27
### Hotfixed
- Fix v66 joining bug "... while syncing objects! The file may be corrupted.", thanks @Timofey1337png on Github, (issue [#52](https://github.com/Szumi57/LethalInternship/issues/52)).
- Fix radar view on computer while a radar booster is active, thanks @Zeta on Discord.

## 0.18.2 [Alpha] - 2024-10-20
### Added
- Play sound when buying, or error page in the terminal for the internship program.
### Changed
- Interns teleport more to try to follow player. They teleport if they see the player, are too far from him and no players can see
the intern teleporting or the destination where the intern will teleport.
- Rework the teleporters, the interns will be inverse teleported randomly like players (unless they are grabbed by a player)
(issues [#39](https://github.com/Szumi57/LethalInternship/issues/39) and [#44](https://github.com/Szumi57/LethalInternship/issues/44)).
- Removed the config for making the interns follow or not the inverse teleported player. See above point.
- Added config for monitoring interns on the radar ship computer, default value to false. Can now teleport interns to the ship like players.
### Fixed
- Fix items invisible in interns hands after entering/leaving dungeon with Cullfactory.
- Fix interns not being able to see the player in ship if doors are closed.
- Fix tooltip for grenade like items showing to the player if an intern grab one.

## 0.18.1 [Alpha] - 2024-10-11
### Added
- Added config to make interns use random suits when spawning. Changed the config to be 3 choices : 0: Change manually | 1: Automatically change with the same suit as player | 2: Random available suit when the intern spawn.
### Changed
- Interns can emote while moving (if player moves while emoting with TooManyEmotes option)
### Fixed
- Fix item to be not grabbable when in shopping cart/wheelbarrow, thanks @AdamHarney on Github, (issue [#46](https://github.com/Szumi57/LethalInternship/issues/46)).
- Fix interns not being able to enter cruiser, thanks @jakeisloud on Discord.
- Small fixes for health and critical state calculation on interns.
- Fix Model replacement on interns not working with late joining mods (Late company, lobby control), thanks @AdamHarney on Github and @Wizardpie on Discord.
- Lot of small speculative fixes for 5th player bug losing control of camera when an intern spawn. Sorry I can not reproduce it, I will keep trying, so do not hesitate do send me logOuput AND modpack code, it helps a lot.

## 0.18.0 [Alpha] - 2024-10-04
### Added
- Compatibility with Model replacement API , More suits, change the suits of interns with X (default, configurable).
- Added a config to automatically change suits of intern when they get affected to you, default to false.
- Compatibility with TooManyEmotes, BetterEmotes (MoreEmotes too but mod deprecated).
- Interns mimic the emote you are doing when they are in a chill state (next to you not moving)
- Added a new order : use C (default, configurable) to make the interns look at what you are looking. Example of use with betterEmotes: You and the interns are applauding, and everyone is looking at a specific player.
- Added config for ignoring Wheelbarrow item (mod), ShoppingCart item (mod), default to true.
### Changed
- The minimum size of interns configurable is now 0.3 (from 0.85).
### Fixed
- Fix interns holding a item weirdly, now the item position should follow the hand accurately.
- Rework the code for giving item to interns, interns grabbing item, interns dropping item. Should work better when dropping items in ship.
- Fix input duplication when leaving the game to main menu and returning.
- Fix compatibility with QuickBuyMenu mod, thanks @Tye-wynd on Discord.
- Fix other player not owning interns unable to damage intern.
- Fix better compatibility with reserved item slot when giving/taking items from interns.

## 0.17.0 [Alpha] - 2024-09-05
### Added
- Lethal Company v64
- InputUtils, change the keybinds for interacting with interns how you want.
- Added config option for intern to grab or not the maneater as a baby, default to false, thanks @ShadowWolf90 on GitHub, (issue [#40](https://github.com/Szumi57/LethalInternship/issues/40)).
- Added config option to spectate or not interns.
- Inverse teleporters works with interns, if they are close to the teleporters or grabbed by player, request from @AtomicJuno on GitHub, (issue [#39](https://github.com/Szumi57/LethalInternship/issues/39)).
- Same with regular teleporters, only the grabbed interns will be bring back to the ship with the player.
### Changed
- Grab and release intern keybinds are now separate, default 'Q' for grab, 'R' for release.
- Debug config simpler with one debug option.
### Fixed
- Fix hard and soft dependencies completely forgotten in the plugin setup... hope compatibility fixes gets better for people now.
- Attempt to fix the 4th player or 5th player (with moreCompany) bug with intern taking control and all that. Really not sure it's fixed, need further testing.
- Fix some more movements for interns, they only teleport when no one is looking at them now.
- Complete rewrite of the behaviour of grabbable intern body, should work better, fixes issue 42, thanks @ShadowWolf90 on GitHub (issue [#42](https://github.com/Szumi57/LethalInternship/issues/42))
- Fix size of intern bodies when dead or grabbed by player.
- Fix dead interns appearing on the dead player spectator UI.
- Fix some more bug with lethalPhones et ReviveCompany.
- Fix picking up and release intern if their weight gets set to 0 with other mods, thanks @ShadowWolf90 on GitHub, (issue [#41](https://github.com/Szumi57/LethalInternship/issues/41))

## 0.16.0 [Alpha] - 2024-08-30
### Added
- Grab interns ! You can grab multiple interns with you but be carefull : their weight and their held item weight gets added to your weight. You may not be able to move after...
- Indicator of state in the name of the intern, an attempt at giving intern more personnality and information.
### Changed
- Removed "Following you" tooltip because of the new indicator in the billboard name above interns.
### Fixed
- Fix some v60 conflict, the maneater should be working with interns, for the mineshaft elevator, for now you can grab interns with you, I will look for a fix so they come with you in the elevator on next update
- Fix some movements and behaviours, the state of looking for players should be working, and the intern should less teleport when losing player.
- Fix some more conflicts with lethalphones, especially when an intern dies
- Fix major bug when a 4th player join lobby (taking control and other weird things), thanks @Dyz89 on Discord
- Fix menu "Lethal Internship" duplicating in the terminal help menu, thanks @Ryyye on GitHub, (issue [#29](https://github.com/Szumi57/LethalInternship/issues/29))
- Fix compatibility with ReviveCompany, you can revive intern now with this mod
- Fix interns keeping items in hand for next round at the end of round, if items are not in the ship

## 0.15.2 [Alpha] - 2024-08-21
### Added
- Added config for internship program title in help menu, be careful, the title will become the command to type in the terminal to access the internship program
### Changed
- Some strings in the terminal, suggestion from @Ryyye on GitHub
### Fixed
- Fix doors not working, looked like a v62 compil problem with the mod, thanks @jakeisloud on Discord, @Ryyye on GitHub, (issue [#24](https://github.com/Szumi57/LethalInternship/issues/24))

## 0.15.1 [Alpha] - 2024-08-20
### Fixed
- Fix softlock at end of game with a client (not host), thanks @Instaplayer on Discord

## 0.15.0 [Alpha] - 2024-08-19
### Added
- Added a landing option for intern, should the dropship land intern on moons or keep them for later ? Type 'land' or 'abort' to change the option.
- Configurable parameters for the internship program. You can now configure :
	- The maximum of interns available to buy, from 1 to 32, default to 16
	- The price of one intern, from 0 to 200, default to 19
	- The maximum health of an intern, from 1 to 200, default to 51
	- The size of an intern, from 85% to 100% of player size, default to 85%
	- The names of the interns, choose between de default names "Intern #(number)", a list of random names of my own (mostly reddit actually),
	or your own list of names.	
	</br></br>
    You can configure the behaviour of an intern too :
	- Should the intern just teleport when using ladders ? default to false
	- Should the intern grab items near entrances (main and fire exits) ? default to true
	- Should the intern grab bees nets ? default to false
	- Should the intern grab dead bodies ? default to false
	</br></br>
	All of those configs are synced with the host, that means that whatever config you have, if you are a client you will use the host's config.
	Not for the log debug stuff though, that's still client side.
### Changed
- Raised default hp to 51, thanks @Ogryn named Finger, on discord for the suggestion
- Spawning from the dropship should be smoother
### Fixed
- SpringManAI patch not working (v60 compatibility)
- Forest giant not targeting players, was actually a conflict with more company, thanks @jakeisloud discord, @doubletime32 on Github (issue [#17](https://github.com/Szumi57/LethalInternship/issues/17))

## 0.14.8 [Alpha] - 2024-08-10
### Fixed
- Turret not damaging players. Thanks @Kimiko on Discord, Imiquel on Github, (issue [#21](https://github.com/Szumi57/LethalInternship/issues/21))
- Conflicts with AdditionalNetworking and ShowCapacity, thanks @wwww on Discord

## 0.14.7 [Alpha] - 2024-08-09
### Changed
- Interns ignore bee nest and dead bodies, configurable on next update.
### Fixed
- Attempt to fix compatibility error type of "[Error  : Unity Log] NetworkPrefab ('prefabName') has a duplicate GlobalObjectIdHash source entry value of: 'value'!", thanks @Adrian on discord.
- Fix for Jester and ForestGiant (can not reproduce for ForestGiant) not targetting player, thanks @Adrian on discord. thanks @doubletime32 on Github, (issue [#17](https://github.com/Szumi57/LethalInternship/issues/17))
- Fix for compatibility with mod FasterItemDropship, thanks me.
- Fix for old bird missiles pushing interns, also errors between old bird and interns (CheckSightForThreat stuff), thanks @Autumnis the Everchanging on Discord

## 0.14.6 [Alpha] - 2024-08-05
### Changed
- Interns are faster on ladders.
- Interns can use ladders even with a two handed item in hands.
### Hotfix
- Fix compatibility with LethalPhones, thanks @crump_laude on discord. Fixed but not functionnal for interns, no change (I hope) for the players. 
- Fix Masked unable to grab interns, thanks @Autumnis the Everchanging on discord.
- Fix bracken unable to grab interns, thanks @random_axolotl on discord.
- Fix terminal commands from base game pages, able to type 'c' to confirm, (issue [#12](https://github.com/Szumi57/LethalInternship/issues/12))

## 0.14.5 [Alpha] - 2024-08-03
### Hotfix
- Fix compatibility with MoreEmotes and ModelReplacementAPI, thanks @Nysvaa on discord. Fixed but not functionnal for interns, no change (I hope) for the players. 

## 0.14.4 [Alpha] - 2024-08-02
### Hotfix
- Fix for "Typing Pro flashlight into the terminal forces you to the interns page preventing purchases of the pro", thanks @Loot Bug on discord.

## 0.14.3 [Alpha] - 2024-08-01
### Hotfix
- Fix for giving item to intern and it floats, (issue [#4](https://github.com/Szumi57/LethalInternship/issues/4))

## 0.14.2 [Alpha] - 2024-08-01
### Hotfix
- Possible fix for compatibility with BepInExFasterLoadAssetBundlesPatcher (issue [#5](https://github.com/Szumi57/LethalInternship/issues/5))

## 0.14.1 [Alpha] - 2024-08-01
### Hotfix
- Fix compatibility with BetterEXP (issue [#2](https://github.com/Szumi57/LethalInternship/issues/2))

## 0.14.0 [Alpha] - 2024-07-31
- Initial release