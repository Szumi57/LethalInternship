![Lethal-internship-logo](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/Lethal-internship-logo.png?raw=true)
# Lethal Internship

Note from HR :
<br/>_As you may or may not know, our great company suffers from this staggering inflation, costs are rising, and budget cuts are on the way. 
<br/>But our dearest executives have found a solution to get the company back on track : 
<br/>
<br/>Interns !
<br/>
<br/>Willing to work, cheap and plentiful, these workers will support you and make your work faster and more efficient.
<br/>Don't worry, they're not intended to replace you.
<br/>So don't hesitate to make use of them and together become 
<br/>
<br/>Great assets to the company_

</br>![interns_example](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/interns_example.png?raw=true)</br>

## Cheap Interns and where to find them

These passionate workers are available in a new section of your shop.
<br/>Buy them in space or on the moon and they will be delivered to you like regular items with the dropship.
<br/>
<br/>**They do not return to the ship**
<br/>Interns will follow the player into the ship when it's time to leave the moon. 
<br/>Make sure they board before taking off, otherwise they will be left behind and die on the moon.
<br/>
<br/>**They always follow you**
<br/>Or at least try to follow you, or another player.
<br/>The moons are not very welcoming and the interns may have (some) difficulties to navigate smoothly in those tricky areas.
<br/>
<br/>**They are fragile**
<br/>But replaceable, less life points and can carry only one object at a time.
<br/>Be patient, they are learning, just like you not so long ago.

## How to use the mod
- A new entry should be present in your help page in the terminal :
![menu](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/menu.png?raw=true)
- To enter the menu, type 'LethalInternship program' or 'pro' or 'in', you should arrive to the info page.
![info_page](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/info_page.png?raw=true)
- From there you can buy intern with 'buy' command or 'buy nameOfIntern' if you know the name of the one you want.</br>
![buy4](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/buy4.png?raw=true) or
![buy_mathew](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/buy_mathew.png?raw=true)
- Scroll on the info page to check all of the available intern and their status.
![status_page](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/status_page.png?raw=true)
- You can revive intern by buying them specifically while in orbit.
- You can revive intern with other mods like 'Revive company', 'Bunkbed revives' and 'Zaprillator'</br>
- Type "evacuation" to send a message to all interns to return to the ship.

## Command system

**Command your interns** <br/>
Interns can be directly commanded through a dedicated command system. <br/>
Two menus are available to help you manage them. <br/> 
<br/>**Manage all your interns** <br/>
![CommandsMenuAll](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/CommandsMenuAll.png?raw=true)<br/>
The main menu lets you see and command all your interns at once. <br/>
From there, you can give them orders such as moving to a location, returning to the ship, waiting, scavenging or managing items. <br/> 
<br/>**Command an individual intern** <br/>
![CommandsMenuOne](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/CommandsMenuOne.png?raw=true)<br/>
Each intern also has their own dedicated menu. <br/>
This allows you to give specific orders to a single intern without affecting the others. <br/>
You can check their current status and access the commands available to them. <br/> 
<br/>**Your interns, your commands** <br/>
Whether you need the whole team to move or just one intern to fetch an item, the command system gives you direct control over what they do.




## Configuration files
Lots of configs are available for you, so go check them !</br>
Mod is compatible with InputUtils so you can change your inputs !</br>
There's also a config file for the identities of the interns (a name, a suit, a voice)</br>
![folder_config](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/folder_configs.png?raw=true)</br>
Identities can be found in a new config file at Your_profile_folder\BepInEx\config\LethalInternship\ConfigIdentitiesDefault.json</br>
If you want to make your own file, name it 'ConfigIdentitiesUser.json' and the default one will be ignored. Details can be found in the default json.</br>
![folder_config](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/folder_config_user.png?raw=true)</br>
To link the voice folder to the intern, simply change the "VoiceFolder" property in the identity you want.

## Fully voices interns
A big thanks to **Mathew Kelly** and his incredible voice acting, there's more than 700 (!!) voice lines for those little guys.</br>
Chilling with you, following, founding loot, panicking, you name it, there's a voice line for every state of mind !</br>
You may know him as **Dragon-V0942** from [FurAffinity](https://www.furaffinity.net/user/dragon-v0942), and you can find some of his voice acting works on youtube [(Voice acting example)](https://www.youtube.com/watch?v=5LGVz-ONeKE).
</br>
</br>
If you want to use a custom voice pack, you must manually extract it into the plugin folder under Audio/Voices.</br>
Custom voice filenames must follow the category naming convention.</br> 
The filename must start with one of the following categories:</br>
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
The underscore (_) is not taken into account when matching the category name.</br>
## Have fun with cosmetic mods !
This mod is compatible with ModelReplacementAPI and all of its users (tooManySuits, MoreSuits, ThiccCompany, etc...).
It is also compatible with the emotes mod, emote in front of intern and they will copy your dance moves !

</br>![Lethal-internship-logo](https://github.com/Szumi57/LethalInternship/blob/master/LethalInternship.Core/Assets/Images/interns_suits.png?raw=true)</br>

## On a more serious note
This mod is very alpha and I still need some polishing.
<br/>I'm just happy to share this project with you, in hope that you find it fun and enjoyable.

## I found a bug !
- -> https://github.com/Szumi57/LethalInternship/issues
