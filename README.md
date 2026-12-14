# Better Colony Commands

Server-side Colony Survival mod with anti-grief protection (with trust on claims), roles and permissions, player moderation, jail and war systems, announcements, chat colors, activity tracking, an economy, home points, teleports and travel, music and sounds placed in the world (audio sources) - and a complete server management in windows (UI).

This is a maintained continuation of Colony Commands, originally by Adrenalynn and continued by Xell, rebuilt and cleaned for current Colony Survival releases. Maintained by Kleator since version 1.0.7.

## Compatibility

- Colony Survival `0.15.1.0`
- Colony Survival `0.15.1.1`
- Colony Survival `0.18.0.0`
- Colony Survival `0.18.0.10`

## Credits

- Original mod: Colony Commands by Adrenalynn.
- Continued through version 1.0.6 by Xell.
- Maintained from version 1.0.7 onward by Kleator.
- Special thanks to Tjohei for most of the ideas and feature requests.
- Special thanks to Crone for the chat coloring system and score system.

## Current Maintenance Notes

- Rebuilt against the current Colony Survival server API and cleaned up for modern saves.
- Added a transport compatibility fallback so rail, elevator and glider interaction still works on current game versions.
- Kept smart quarter block placement intact by reserving clicks only for actual transport targets.
- Default anti-grief config is generated in the world's `modconfigs` folder if no config exists yet.
- The anti-grief join notice is delayed and also shown as a small popup because the game chat can remain collapsed on join.
- Set `ShowJoinPopup` to `false` in `antigrief-config.json` if you only want the chat line, and `ShowJoinChatMessage` to `false` (or untick it in `/bcconfig` → Anti-Grief & server) to send no "Anti-Grief protection enabled" chat line to anyone.

## Files (config and data) - since 1.3.0

All config and data files of this mod are in the world's **`modconfigs`** folder: `gamedata/savegames/<world>/modconfigs/` - one folder for the configs of all mods, so the world folder stays tidy (the mod folder itself is replaced by Workshop updates, so nothing is kept there). Example: `gamedata/savegames/MyWorld/modconfigs/antigrief-config.json`. The folder is created at the first start. The game's own files - `permissiongroups.json`, `permissionusers.json`, `worldconfig.json`, the world data - stay in the world folder where the game expects them.

**Coming from 1.2.0 or older** (files loose in the world folder): nothing to do. At the first start with 1.3.0 - before anything is read - every file of this mod is moved into `modconfigs/` automatically (`antigrief-config.json`, `bcc-*.json`, `chatcolors.json`, `blacklistedwords.json`, `announcements.json`, `jail-*.json`, `travelpaths.json`, `playeractivity.json`, `banned-players-log.json`, `roleplay-banned.json`, `war-permissions-to-restore.json`, the self test files, each with its `.bak`, and the folders `bcc-audio/` and `bcc-permission-backups/`); the server log lists what was moved. Afterwards only `modconfigs/` has them: old files whose content is already in `modconfigs/` (copied over earlier) are removed from the world folder. A file in `modconfigs/` with other content is never overwritten - it wins, and the old one is kept in `modconfigs/migrated-old/`. Later starts find nothing left to move. Going back to an older version: move the files back into the world folder first, older versions don't look in `modconfigs/`.

## Anti-Grief

This mods adds an anti-griefing mechanism to the server.
Regular players can't change 50 blocks around the spawn point and 50 blocks around other player banners.
Both values can be adjusted.
Furthermore players are auto-**jailed** if they kill more than 2 foreign colonists, auto-**kicked** if killing more than 5 and auto-**banned** if they kill more than 6 foreign colonists.
Those values can be configured in the config file, set them to 0 to disable the feature.

**Players in protected areas can't be hurt by other players - and can't hurt them** (since 1.3.0, `PlayerProtection` in *antigrief-config.json* or `/bcconfig` → Anti-grief):
- `SpawnAndClaims` (default): the spawn area, custom protected areas and every claim (banner area).
- `SpawnOnly`: the spawn area and custom protected areas. `ClaimsOnly`: only claims. `None`: no protection, every player can hurt every player everywhere (and colonists, see below).
- The rule works both ways: as soon as one of the two players stands in a protected area, the hit does no damage - also when the attacker stands outside and shoots in, and when a player inside shoots out. Covers every kind of player hit (shots, clicks, rocket and grenade blasts of weapon mods such as Better Modern Weapons). The attacker gets a short chat notice (at most every 5 seconds).
- Monsters still hurt everybody everywhere, and your own hits (your own rocket blast) still hurt you.
- `ProtectColonists` (default off): the same rule for colonists - a colonist in a protected area takes no damage from players, and a player standing in a protected area hurts no colonist anywhere. Monsters and colony guards are not affected.

**Killed colonists come back** (since 1.3.0, `RespawnGriefedColonists`, default on): a colonist killed by a foreign player (not an owner of the colony, no war on both sides) comes back for free at the closest banner of its colony right away and takes over the job the dead one had (if no other colonist took it in the meantime) - griefing doesn't weaken the colony. The owners get a chat notice. The kill still counts for jail / kick / ban.

Players are also able to whitelist friends by writing **/antigrief banner [friendly-player-name]** in chat - the friend may then build on all of your claims (banner areas) - or, per claim and with a window, with **Manage Permission** (see "Trust on Claims" below).

Last but not least players with master permission **mods.scarabol.antigrief** are able to define custom protected areas.
Use **/antigrief area 10 10** to restrict regular players from changing blocks in an area 10 blocks around your current position.

To **disable anti-grief** in case you play with friends only, just set the protection ranges in the *antigrief-config.json* file in your world's `modconfigs` folder to *-1* each. The message on joining the server will still show up, but it has no effect then.

## Activity-Tracker

This mod adds an player activity tracker. It updates a last seen timestamp for each player, on each player login, logout or world auto-save. Furthermore the total time played is tracked.

Use **/lastseen [playername]** to view the timestamp for a player.

Use **/top time** to view a top ranking with the most time played.

If a tracked gap since a player's last recorded activity would add more than 24 hours of playtime in one go, it's discarded (logged as a warning) instead of being added - this guards against implausible totals from a connection that dropped mid-load or similar, rather than crediting a stale timestamp as played time. This only prevents *future* bad gaps; an already-corrupted total in `playeractivity.json` needs a manual edit (that file lives at `gamedata/savegames/<worldname>/modconfigs/playeractivity.json`).

## Announcements

This mods adds a welcome message and automatic announcements to the game.
See *announcements.example.json* and place it in your world's `modconfigs` folder, like */gamedata/savegames/mysavegamename/modconfigs/announcements.json* to activate them.

## Colonists Cap

This mod can set a maximum for each players colonists number. Each colonist beyond the limit will be killed. By default the limitation is disabled.

Players with **mods.scarabol.commands.colonycap** permission can use **/colonycap [max-number-of-colonists] [check-interval-delay]** to configure a limit or **/colonycap -1** to disable the limitation.

It is also possible to use different colonist limits based on player tier (group) and even colonist limits per colony and difficulty settings.
Add **ColonistCapacityTiers** to *antigrief-config.json* as an array with the different tier. The tiers have to be assigned to groups as a permission **mods.scarabol.commands.colonistcapacity.tier1** .tier2 and so on.

For limits per colony and tier add **ColonistLimitsColonyDifficultyTiers** to *antigrief-config.json*. It uses the same permission tiers as above but for each tier you can define an array of limits which is based on the colony difficulty settings, aka number of zombie spawns. For both day and night zombies they range from 'none' to 'very high' (1-5). Those are added together as difficulty so there are 10 possible difficulty settings.

## Fast Travel System

When a travel path is set up, a player approaching the spot gets automatically warped to the end point.

Creating travel paths requires permission **mods.scarabol.commands.travelpaths**. Edit *DefaultWarpRange* in *antigrief-config.json* to change the range for warping spots (how close a player has to be).

Use **/travel** to start a travel path and type it again to set the end point.

Use **/travel start** to reset the start point and **/travel remove** near a travel path to remove it.

## Whispering

Use **/whisper [playername] hello friend** or **/w [playername] hello friend** to send a chat message to a specific player instead of the complete server.

## Spam-Protect

Use **/mute [playername] [minutes]** to block a player from EVERY chatting for certain minutes.
After timeout the player is automatically unblocked or one can use **/unmute [playername]** to remove the blocking manually.

Muting and Unmuting players requires the **mods.scarabol.commands.mute** permission.

## Online Backup
Add **OnlineBackupIntervalHours** to *antigrief-config.json* to enable a regular online backup. Please note that a regular offline backup is still highly recommended!

## Jail System

The jail is an extension for the Anti-Grief system. Admin or staff members can throw players into jail as punishment. A jailed player can only move within the defined jail area. Should a player try to escape repeatedly his/her jail time will be automatically extended (configurable).
Getting jailed is also available as punishment option for killing another player's colonists.

Use **/setjail x y z** to define the server jail at your current position. x y z defines the dimensions of the jail. 
**Notice:** The jail will automatically create a protection area with its range. You might want to create a larger protection area instead, depending on your actual jail build.

Use **/setjail visitor** to define a visitor position for people wanting to visit the jail and its inmates. This position can be outside or inside the jail, visitors are always free to move.
Requires permission **mods.scarabol.commands.setjailposition**

Use **/jail {player} [time] {reason}** to send a player into jail. The default jail time is 3 minutes or you can specify the exact amount. Reason can be any text (including white spaces) but don't start it with a number (would be taken as time value instead).
Requires permission **mods.scarabol.commands.jail**

Use **/jailrelease {player}** to release a player from jail for good conduct. Players will be released automatically after their time is done.
Requires permission **mods.scarabol.commands.jail**

Visitors can use **/jailvisit** to visit the jail (if the visitor position was set). Visitors are completely free to move and can leave anytime.
For convenience there is also **/jailleave** which will warp a visitor to the position where he/she used /jailvisit. Just in case they have no others means to leave.
No permissions required for both commands

A jailed player can use **/jailtime** to check his/her remaining time in jail. Once the time is done the player will be automatically released and teleported to spawn.
No permission required

Use **/jailrec [player]** to check the jail history records. With a player name given it will show all jail records for that player. Without player name it will show the last 10 jail actions.
Requires permission **mods.scarabol.commands.jail**

## War system

The war system supports roleplay and player / colony war. Players that enable war are allowed to kill NPCs of other players that also have war enabled.
**/war start [ 120m | 2h | 4h ]** to enable war mode. The default duration is 2 hours (can be changed by config file) and can be extended. Up to the next server restart (war mode does not get saved).
A player needs to be at an active colony with colonists to start wars.
**/war** Lists all players that currently have war mode enabled and their remaining time
**/war end** Can be used by staff to end ongoing wars. Requires permission **mods.scarabol.commands.endwar**


<dl>
<dt>Configurable Settings</dt>
<dd>After the first start a new file jail-config.json will be generated in the world's modconfigs folder (gamedata/savegames/&lt;worldname&gt;/modconfigs).</dd>
<dd>defaultJailTime: 5 Minutes, can be adjusted to any value</dd>
<dd>graceEscapeAttempts: 3. Number of escape attempts after which additional jail time is added. Set to 0 to disable.</dd>
<dd>protection-ranges.json contains a new entry NpcKillsJailThreshold, similar to kick and ban thresholds. If unwanted, set the value higher than the kick threshold to disable jailing as punishment option.</dd>
<dd><b>restoreGroupsOnRelease</b> (bool): if true, a released player is restored to whatever permission group(s) they actually had before being jailed, instead of always <b>defaultGroup</b>.</dd>
<dd><b>rolesGrantedOnJail</b> (list of group names): granted in addition to <b>prisonerGroup</b> while jailed, automatically removed again on release.</dd>
<dd><b>rolesGrantedOnRelease</b> (list of group names): granted in addition to whatever group(s) the player is restored/set to on release.</dd>
</dl>

## Colony Names

Use **/setcolonyname {new name}** to rename the colony whose banner is closest to you, regardless of ownership. Requires permission **mods.scarabol.commands.setcolonyname**.

If **blacklistedwords.json** exists in the world's `modconfigs` folder (see blacklistedwords.example.json), colony names are checked every ~10 seconds against it. A newly placed banner with a blacklisted name is renamed to the game's own default (`{OwnerName}'s Colony`); an existing colony renamed to a blacklisted name is reverted to its previous name. The owner is warned in chat either way. This is a moderation net, not a hard block - repeatedly trying to dodge it with special characters risks the colony being purged by staff.

If the replacement name would itself still be blacklisted - e.g. `{OwnerName}'s Colony` when the player's own name contains a blacklisted word - a generic `Colony {id}` name (which can never match a word-based rule) is used instead, so a bad player name can't produce a permanently-stuck bad colony name.

Every time the mod has to correct a name this way, it logs a warning to the server console with the rejected name, the corrected name, and the exact rule from **blacklistedwords.json** that matched - e.g. `ColonyNameGuard: colony name 'ExampleBadWord' matched blacklistedwords.json rule 'f+u+c+k+', reset to 'Kleator's Colony'` - so staff can see what triggered it without having to guess which entry fired.

Each entry in **blacklistedwords.json** is a regex pattern (.NET regex syntax), matched case-insensitively against the colony name after it's been lowercased and stripped of accents and all non-alphanumeric characters (spaces, punctuation, symbols). A plain word (e.g. `"badword"`) is already a valid pattern matching that literal substring, so a simple word list works unchanged. Because spacing/punctuation is already stripped before matching, patterns generally don't need to account for it - `\b` word boundaries won't behave usefully since the normalized name has none left. Character classes are useful for leetspeak-style letter substitution, e.g. `"f+u+c+k+"` also catches repeated letters like "fuuuck", and `"[a4]+ss+h+[o0]+l+e+"` also catches "4ssh0le". blacklistedwords.example.json ships with a starter list (75 entries) covering common profanity/slurs in English, German, French, Spanish, Italian, Portuguese and Dutch - it's a starting point, not exhaustive, and worth extending for your community. An invalid regex entry is logged and skipped rather than breaking the whole list.

## Reloading Config

**/bcreload** reloads this mod's config files from disk without a server restart: `antigrief-config.json`, `chatcolors.json`, `travelpaths.json`, `blacklistedwords.json`, `jail-config.json`, `announcements.json`, `bcc-settings.json` and `bcc-playersettings.json`. Requires permission **mods.scarabol.commands.bcreload**.

It deliberately does *not* reload runtime/history data - `playeractivity.json`, `banned-players-log.json`, `jail-log.json`, `roleplay-banned.json` or war status - since those track live state rather than admin settings, and reloading them could discard in-memory progress (e.g. a player's playtime since the last autosave) or restart a background timer a second time (jail release checks, colony name scans, war status checks, announcement broadcasts all self-reschedule and are only started once, at world load).

## Teleport Requests

**/tpa {playername}** sends a teleport request to another player. Requires permission **mods.scarabol.commands.tpa.self**. The target has 60 seconds to respond with **/tpaccept** or **/tpadeny** (no permission required for either). On accept, both players are notified and the requester is teleported to the target after a 3 second countdown, so they're not teleported without warning.

## Writing Player Names

A lot of the commands require the name of a player as target. Names of players can sometimes be hard to type due to international character sets. For all commands the name can be specified in different ways:

**/command 'player name with blanks'** enclose the player name with single quotes. Always works, for any command.

**/command #12345678** use a 8 digit hash instead of the name. The hashes are printed out by the **/online id** command.

**/command Aldric Stormvale** for commands where the player name is the only (or last) argument - `/groups`, `/kick`, `/list`, `/lastseen`, `/killplayer`, `/killnpcs`, `/unmute`, `/tpa`, `/antigrief` - an unquoted multi-word name works without quotes too, since there's nothing after it the parser could confuse it with. The same applies to `/ban {name} {days} {reason}`, `/mute {name} {minutes}`, `/rpban {name} {duration} {reason}` and `/jail {name} {time} {reason}` **when a numeric time value is given** - it's used to unambiguously locate the end of the name. Without a time value, or for commands that take a player name *and* other free-form text with nothing to anchor on (`/warp`, `/trade`, `/whisper`), an unquoted multi-word name is still ambiguous and needs quotes.

**/command PlayerName1** splitscreen profiles show up with a name like `PlayerName 1` (the main account's name, a space, then the profile number). Player name matching ignores whitespace differences as a fallback, so typing the profile name as one word also resolves to the right profile, without being confused with the main account (an exact match, e.g. plain `PlayerName`, always wins first). This also means minor extra/missing spacing anywhere in a name is tolerated.

**/command &lt;steamid&gt;** if all of the above fails one can use the full steamid also

Use **/groups {playername}** to list the permission group(s) a player is explicitly assigned to. Requires permission **mods.scarabol.commands.groups**.

## Chat Formatting

**chatcolors.json** (see chatcolors.example.json) controls both the per-group chat coloring and the overall layout of every chat line, via a top-level **Format** string:

```json
{
	"Format": "{name}{rolename:top}{rp}> {message}",
	"Groups": {
		"god": { "prefix": "[God]", "prefixcolor": "red", "name": "yellow", "text": "#00ccff" }
	}
}
```

`Format` is recognized regardless of whether the `Groups` wrapper is present - if it's missing, every other top-level key is treated as a group automatically, so adding `Format` to an existing flat file (without moving the groups into `Groups`) also just works. Old-style files with neither key still load fine too and use the default `Format` shown above.

Placeholders available in **Format**:

- `{name}` - the player's name, colored by their highest-priority matching group.
- `{message}` - the chat text.
- `{rp}` - the `[RP]` roleplay marker, when the player has `/rp on`.
- `{rolename:top}` / `{rolename:bottom}` - the colored tag of the player's highest- or lowest-priority matching group, or nothing if none match. Priority follows the role tree from the top, as in the role window (a role, then the roles it includes, strand by strand); a role that another of the player's roles includes - like a default role every time role inherits - only counts if the player has nothing above it. Example: Explorer + Gatherer + Lumberjack + Farmer shows Farmer; Explorer + Scientist + Overseer shows Overseer. Groups that aren't roles come last, in declaration order. **`prefix` is used exactly as written, with no brackets added** - include your own, e.g. `"prefix": "[God]"` or `"prefix": "<b>[Owner]</b>"`, so nothing gets double-wrapped.
- `{rolename:<groupname>}` - that specific group's tag, only if the player currently matches it, else nothing.
- `{role:<groupname>;string:"literal text"}` - outputs the given literal text only if the player currently matches `<groupname>`, else nothing. Useful for building a custom sentence around a role, e.g. `{role:god;string:"This user is Owner: "}{rolename:god}`.

A role tag only shows up for a player who actually has the matching **`mods.scarabol.commands.betterchat.<groupname>`** permission granted (via your permission groups config) - adding an entry to `chatcolors.json`'s `Groups` only defines its look, it doesn't grant it to anyone. A player with none of the configured groups sees empty tag placeholders (just `{name}{rp}> {message}`).

### Name tags above the head - since 1.3.0

The name other players see above a player's head shows the role tag of his highest role and the `[RP]` marker, like his chat line - as plain text: the game shows the name tag without colors (rich text tags would appear as text), so they are left out. Two more top-level keys in **chatcolors.json** (also in `/bcconfig` → *Chat line and name tag format*):

```json
{
	"Format": "{rolename:top}{name}{rp}: {message}",
	"NameTags": true,
	"NameTagFormat": "{rolename:top} {name} {rp}",
	"Groups": {
		"god": { "prefix": "[Owner]", "prefixcolor": "red", "name": "orange" }
	}
}
```

- `NameTags` (default `true`): `false` = the game's plain names.
- `NameTagFormat`: template for the name tag - same placeholders as `Format`, without `{message}`. Default `{rolename:top} {name} {rp}`: with the file above a god shows `[Owner] Kleator`; placeholders that are empty for a player leave no double spaces. Empty = `Format` without `{message}` and the separator before it (here `[Owner]Kleator`).
- Like the chat line, the tag shows the player's **highest** role; `{rolename:bottom}` or `{rolename:<role>}` add further role tags.
- No client mod needed: the server puts the names into the clients' name table. A client sets the name above a player once, when it first sees him - a change (roles, colors, format, `/rp`) shows the next time that player comes into sight: after joining, or after being out of sight (more than 150 blocks away for 5 seconds).

## Windows (UI) - since 1.1.0

Everything works in chat **and** in windows (server popups - no client mod needed).

- **`/help`** opens the command window: only commands you may use, grouped by mod (Better Colony Commands first, then every other mod), filter, paging. **Details** shows description, usage and one input field per parameter plus **Execute**. Commands you have no permission for are not listed; their details page has neither input fields nor an Execute button, and every click is re-checked on the server. `/help chat [page]` lists in chat (like `/pytoniahelp`), `/help <command>` shows details.
- **Output windows**: info commands typed in chat (`bcc-settings.json` → `Ui.WindowCommands`, default `/top`, `/mtop`, `/online`, `/lastseen`, `/groups`, `/banlog`, `/jailrec`, `/inactive`, `/list`, `/roles`, `/roletime`, `/money`, `/baltop`, …) show their output in a window with paging. Commands started from the help window always show their output in a window (other mods' commands answer in chat - their output can't be captured).
- Every window has **Back** (previous page) and **Close**. Lists scroll on one page; only beyond `Ui.MaxLinesPerPage` lines (default 500) they continue on further pages with **< Prev / Next >**.
- Every command executed from a window is logged in the server log with player, full command line and result (`[BCC UI]`).
- The game's own commands are listed too (mod "Colony Survival") with the permissions the game checks; commands the game doesn't check get an auto-created `colonysurvival.cmd.<command>` permission.
- **Players** choose: `/bcui exclude <command>` / `/bcui include <command>` / `/bcui on|off` / `/bcui reset` / `/bcui list`, or the **My settings** window (`/bcsettings`).
- **Server** default: `Ui.Enabled` (master switch) and `Ui.ExcludedCommands` (never a window) **always override** the player settings - editable in `/bcconfig` → "Windows (UI)".
- Rich text is shown in all windows. `<size>` (and other layout tags) are removed from player-defined names (colonies, banners, players) in chat and UI, so a name can never appear oversized.

## Economy - since 1.1.0

`/money [player]`, `/pay {player} {amount}`, `/baltop [page]`, `/exchange {tomoney|tocoins} {amount}`, admin `/addmoney`, `/removemoney`, `/setmoney` (`mods.scarabol.commands.economy.admin`). Settings in `bcc-settings.json` → `Economy` (`Enabled` switches the whole module off, `CurrencyName`, `StartingBalance`, `PassiveIncomeIntervalMinutes`, `PassiveIncomeAmount`, `ShowHud`, `AllowPay`, `PytoniaSync`, `TraderIntegration`, `TraderExchangeEnabled`, `TraderCoinValue`, `TraderSnapshotIntervalSeconds`). Balances are stored in `bcc-economy.json` (with `.bak` and a log of the last 300 transactions).

- **Pytonia Automation installed**: its economy stays in charge (it answers `/money`, `/addmoney`, `/setmoney`, `/removemoney`); Better Colony Commands forwards all its own operations to it and mirrors every balance into `bcc-economy.json`. If Pytonia Automation is removed, Better Colony Commands simply continues with the mirrored balances (and imports anything newer from `pytonia-automation.json`). If it comes back, changes made in the meantime are pushed back. A three-way merge (current BCC value + changes in Pytonia since the last common state) makes sure no change from either side is lost.
- **THE TRADER** (Trader Coins are stockpile items): coin stocks are snapshotted while it runs, `/exchange` converts coins and money. When THE TRADER is removed, each colony's coins are converted into money for its owners (`TraderCoinValue`), owners are told on their next join, and the leftover placeholder coins are removed from the stockpile so nothing is counted twice.

## Random Teleport - since 1.1.0

**/rtp** teleports you to a random safe spot `Rtp.MinDistance`..`Rtp.MaxDistance` blocks around your current position (default 100..1000). You land at most 2 blocks above the ground (never inside it); where the target chunk isn't loaded yet, the height is corrected as soon as it is, and fall damage is cancelled until your first landing. Cooldown `Rtp.CooldownSeconds` (default 300; permission `mods.scarabol.commands.rtp.nocooldown` bypasses it). Never lands in water and (configurable) never in the spawn/custom protection areas or in foreign banner areas. Disabled with `Rtp.Enabled: false`.

## Roles and Role Time - since 1.1.0

- **/roletime** shows your online time, the next role you will reach and the time left, and every role still ahead of you (next role first - roles you already have are not listed). Time based roles are a feature of **Pytonia Automation** (`pytonia-automation.json` → `Roles.<role>.RequiredHoursOnline`); `/roletime` and the "Time based roles" section in `/bcconfig` only exist while it is installed.
- **/roles** lists every role with its chat formatting. Wherever a role is mentioned (`/roles`, `/groups`, `/roletime`, `/permissions`) it is shown with the formatting of its `chatcolors.json` group (prefix with prefix color, otherwise the name color).

## Role Management - since 1.1.0

`/bcconfig` → **Roles, permissions & role formatting** (permission `mods.scarabol.commands.config`):

- All roles (the game's permission groups) as a **tree**: a role inherits every permission of the roles below it (multi-level). The structure is read from the existing `permissiongroups.json`; on the first change the game's default file is copied into the world folder. The game's permissions are reloaded after every change, a backup is kept as `.bak`.
- **Create** a role (optionally placed under a role and inheriting from another), **delete** it (with confirmation, not the default role), choose the **default role** for new players.
- **Safe from game updates**: a copy of the permission groups and the game version it belongs to is kept in the world's `modconfigs` folder (`bcc-permissiongroups-backup.json`). If a game update resets `permissiongroups.json` (some hosts put the game's default `gamedata/settings/permissiongroups.json` back), the last state is restored at the next start as the world's own `permissiongroups.json` and the permissions are reloaded before anyone joins; the reset file is kept in `modconfigs/bcc-permission-backups/` and admins get a chat notice. Changes made without a game update (role editor, file edits) simply renew the backup. `/bcconfig` → **Permission groups backup** shows the status and switches it off (`Permissions.RestoreGroupsAfterGameUpdate`, `Permissions.KeepBackups`).
- **Who has a role** is read from the game's live data exactly like the chat role tag sees it: roles in the player's entry, the **default role** (players without an entry, and players whose entry the game created as a copy of the default role - the game copies its permissions instead of its name), and roles held **through a higher role** ("through ...", no Add/Remove button - change the higher role). Each role page lists these players (recently online first, up to `Ui.MaxLinesPerPage`), the player page shows "Add" only for roles the player really doesn't have. A role can't be added twice; "Remove" takes every copy away (for the default role also the copied permissions). Duplicate roles in `permissionusers.json` are cleaned up at start and when a player joins.
- **Test** a role (button in the role list and on each role page, or `/roletest {role}`): your roles are saved, you get only that role for 2 minutes and then your own roles back automatically. You are told in chat right after the switch; `/roletest end` (or "End test now" in the window) stops early and always works, even if the tested role may not manage roles. The saved roles are in `modconfigs/bcc-roletests.json` before anything changes, so they also come back after a disconnect, when the server stops, and after a crash at the next start. Own permissions (not from a role) stay active during the test.
- Each role has its own page: **rename** (updated everywhere - other roles, players in `permissionusers.json`, `betterchat.<role>` and `permissions.setgroup.<role>` permissions, `chatcolors.json`, `jail-config.json`, Pytonia Automation, home limits), **chat formatting** (tag, tag color, name color, message color; the role gets the `betterchat.<role>` permission automatically, chat priority follows the tree), **inheritance** in both directions (loops are refused), **players** with the role (add/remove), **own permissions** (add by name or pick from every known permission with its mod), **Pytonia Automation values** (online hours, time based exclusion, homes, max colonies) or the home limit.

## Player Moderation - since 1.1.0

`/players [search]`, the **Players** button in `/help` or `/bcconfig` → **Player moderation** (permission `mods.scarabol.commands.playermoderation`):

- All players of the server, **last online first**, searchable by name or SteamID, filters *All / Online / With incidents / Banned*. Bans, jail, mutes, roleplay bans and the number of incidents are visible directly in the list.
- **Player page**: status and position; **Teleport to player, Kick, Mute/Unmute, Jail/Release, Ban/Unban** (ban with confirmation - like `/ban` it deletes colonies the player owns alone); **online time**; **money**; **roles** and **own permissions**; **colonies & banners** (rename, teleport, remove as owner, delete) and the **Pytonia Automation colony limit**; **homes**; the **moderation history** (bans, jail sentences, kicks, mutes, roleplay bans, blocked colony names, killed colonists, admin changes) with **notes** and **warnings**.
- **Warnings** pop up for the player (on the next join if offline) until they confirm them with OK.
- Only moderators see the "Players" button and can open the overview.
- **Where roles and permissions work:**

  | How the world runs | Roles & permissions |
  |---|---|
  | Dedicated Steam server | work for every player |
  | Hosted for friends (Host menu) | work for the guests; the host always has every permission (the game treats the host as server admin); roles are stored with the world |
  | Singleplayer, LAN | don't work - the game connects players without SteamID, gives them every permission and can't store roles |

  Better Colony Commands shows an orange note about this on the role, permission and moderation pages.
- **Singleplayer and LAN games:** the game connects players without SteamID and gives them every permission (that's how the game itself works) - permissions and the moderator restriction only apply on a Steam server, and roles can't be stored for such players.
- Each action also needs its usual permission (`kick`, `mute`, `jail`, `ban`, `economy.admin`, `config`, `setcolonyname`, `purgebanner`, `warp.self`, ...); buttons without it are disabled. Everything is logged (`[BCC UI]`) and stored in `bcc-moderation-log.json`.

## Trust on Claims - since 1.1.0

Next to **Manage Owners** in the game's Colony tab every owner gets a **Manage Permission** button (also `/trust`, or from the `/help` window): it lists who may build on this claim (the colony's banner area) and lets you add players - online players first, everyone else by searching their name - and remove them again. Opened from the Colony tab, **< Back** returns to it. With **Angry Guards** installed each trusted player has a **Guards: friendly/hostile** toggle (friendly light green, hostile red) (Angry Guards' friend list of the owners, valid for all their colonies). **Player** opens that player with all of your claims: trust or remove per claim, **Trust on all my claims**, **Remove from all**, and the guards toggle. Trusted players may build and place banners in the banner area like an owner; stockpile and jobs are shared with the game's "Manage Owners". Stored as own permission of the trusted player (`mods.scarabol.antigrief.banner.colony.<10-digit colony id>`; `/antigrief banner` stores `mods.scarabol.antigrief.banner.<owner steamid>` for all claims of that owner).

`/trust` (window of your active colony), `/trust {player}` (that player and all your claims), `/trust add|remove {player}`, `/trust list` (chat, active colony).

## Home Points - since 1.1.0

`/sethome [name]`, `/home [name]`, `/homes` (opens the **My homes** window: teleport, set, delete), `/delhome [name]`. Limits per role in `bcc-settings.json` → `Homes` (`DefaultLimit`, `RoleLimits` - imported from Pytonia Automation's roles on first start, also editable on each role's page; `-1` = unlimited). Home points are part of Better Colony Commands (data in `bcc-homes.json`). Coming from **Pytonia Automation**: its homes are imported automatically at start (only ones Better Colony Commands doesn't know yet) and its role home limits once; Better Colony Commands' commands answer even if an older Pytonia Automation still has its own home module. Pytonia Automation's home permissions are migrated once per world: `pytonia.automation.home` → `bcc.cmd.home` + `bcc.cmd.homes`, `.sethome` → `bcc.cmd.sethome`, `.delhome` → `bcc.cmd.delhome` (for roles and for players with own permissions, also when granted through a parent like `pytonia.automation`); a Pytonia permission nobody had goes to the all-permission roles, so the commands stay as restricted as before.

## Audio Sources - since 1.2.0

Admins place music and sounds in the world - lobby music at the spawn, a bell in the village, ambience in a cave. Window **/audio** (also `/bcconfig` → *Audio sources*), permission `mods.scarabol.commands.audio`.

**Tracks** are the Ogg Vorbis files (`*.ogg`, the game's audio format - convert mp3/wav e.g. with Audacity) in the world's folder `gamedata/savegames/<world>/modconfigs/bcc-audio/`. Put files there and restart the server; every file becomes a track named after it. Other formats (mp3, wav, m4a, flac, ...) can't be played by the game - the window lists them with how to convert them (e.g. `ffmpeg -i song.wav -c:a libvorbis -q:a 5 song.ogg`; best source: WAV). Every player downloads all files once when joining (cached afterwards), so keep them small (mono, 96-128 kbit/s) - the window shows the total size. Per track: which volume slider of the players applies (*Ambient*, *Effects* or *Master*) and how it is loaded (tracks over 5 minutes are streamed from disk, shorter ones kept compressed in memory) - takes effect after a restart.

**Sources** (`bcc-audio.json`) are placed at your position (`/audio add <track> [name]` or *Add here* in the window) and have these settings - all changeable at any time, live:

| Setting | Meaning |
|---|---|
| Spatial | **Positional**: real 3D sound, louder the closer you are, smooth fade-out up to the range (done by the game client). **Area**: same volume everywhere inside the inner radius, fading out between inner radius and range, not directional - e.g. lobby music for the whole spawn. |
| Range, Inner radius | Audible distance in blocks (up to 4096). Positional sources: the exact range of every source is prepared at server start; a range changed while the server runs uses the nearest prepared step (`Audio.RangeSteps`, default 8 ... 1024) until the next restart - the window says so. |
| Volume | 1-100 % (in steps of `Audio.VolumeStepDb`, default 2.5 dB). The players' own volume sliders apply on top. |
| Loop, Loop crossfade | Repeat the track. Crossfade = seconds the end overlaps (fades into) the start of the next round; 0 = seamless loop. |
| Fade in / Fade out | Soft start when it starts for a player (or comes back after being blended out), soft end when it is stopped, its duration is over or its time condition ends. |
| Synced | Looping *In range* sources: everyone hears the same moment of the track (like a radio); off = from the beginning for every player who comes into range. |
| Trigger | **In range** (plays while a player is near), **Enter** (a player comes within the trigger radius), **Click** (right-click the block at or directly below the source - e.g. a jukebox block), **Join** (a player joins within the trigger radius), **Interval** (every N real minutes), **Daybreak**, **Nightfall**, **Time of day** (in-game hour), **Manual** (`/audio play`, the window, other mods). |
| Who hears it | Enter / Click / Join: everyone in range, or only the player who triggered it. |
| Duration, Cooldown | How long a triggered start plays (0 = once through the track, or until stopped / the time condition ends if it loops); minimum time between two triggered starts. |
| Plays | Always, only during the day or only at night. |
| Channel, Priority | Blending: sources with the same channel name never play at the same time for a player - only the highest priority (then the nearest) is heard, the others fade out and come back when it ends. With equal priority another source takes over only when it is clearly nearer (no switching back and forth between two). Empty channel = mixes freely with everything. |
| Sync with | Follows another source's timeline: always the same point in the music and the same loop rounds; a triggered start joins there instead of starting from the beginning. Trigger, track, volume, range, fades and everything else stay the source's own. Use the same track or a version of the same length (e.g. a muffled indoor version) and put both into the same channel - the hand-over between them is then seamless. Renaming follows, deleting the other source frees it. |

**Only players in range get anything.** A source at the spawn is only played for the players at the spawn; nobody else gets a single packet for it.

**Markers:** `/audio show` (or *Markers* in the window) switches markers on/off for yourself (default off): a label above every source near you (name, settings, state) and its range as a ring of small notes.

Commands: `/audio` (window, or list in chat), `/audio tracks`, `/audio add <track> [name]`, `/audio remove|move|tp|play|stop|on|off|info|edit <name>`, `/audio set <name> <setting> <value>` (any setting, e.g. `/audio set lobby Volume 60`, `/audio set lobby Trigger Nightfall`), `/audio show`, `/audio near`. Global settings: `bcc-settings.json` → `Audio` (also in `/bcconfig` → *Audio settings*): `Enabled`, `RangeSteps`, `VolumeStepDb`, `QuietestDb` (restart needed), `FadeStepSeconds`, `UpdateMilliseconds`, `MarkerDistance`, `MarkerRings`, `WarnTotalMegabytes`. Other mods: `BccApi.GetAudioSourceNames()`, `PlayAudioSource(name, player)`, `StopAudioSource(name)`, `SetAudioSourceEnabled(name, on)`.

*How it works and its limits:* the game can't change the volume or range of a sound that is already playing, and it has no fade-in. So every track is registered at server start in all range and volume steps (one shared download per file), and Better Colony Commands switches between them at the same position in the track. Positional distance fading is perfectly smooth (done by the client). Fades, loop crossfades, Area distance fading and channel blending are made of short volume steps (`Audio.FadeStepSeconds`); with high volume differences these steps can be audible as small clicks - longer fades sound smoother. Stopping always ends with the game's own short fade.

## Protected Areas and Colonists - since 1.1.0

If colonists or job blocks (not the player) try to change blocks in a protected area (spawn, custom areas, foreign banner areas, water placement), the change is blocked silently and the colony's owners get **one** notice per session in the game's notification list (with position and reason). Marking it read or deleting it acknowledges it; no more chat messages for every block.

## Mod List - since 1.1.0

**/modlist [page|name] [az]** (window or chat) lists every installed mod with preview image, version and description - most recently updated on this server first (newest file in the mod folder), or A-Z. **Details** shows author, website, game versions, long description and the **complete version history** (newest first). Settings: `ModList.Enabled`, `ShowImages`, `MaxImageKilobytes`, `ShowBaseGame`, `HiddenMods`.

**How a mod appears correctly** - in its `modInfo.json` entry:

| Key | Required | Meaning |
|---|---|---|
| `name`, `version`, `description`, `dllpath`, `compatibleversions` | standard | name, version, short description (list), mod folder (via the DLL), game versions |
| `author`, `homepage`, `workshopid` | optional | shown on the details page (`workshopid` is detected automatically for workshop mods) |
| `longdescription` | optional | string (with `\n`) or array of strings, rich text allowed |
| `previewimage` | optional | image path relative to the mod folder; otherwise `preview.png/.jpg`, `icon.png`, `thumbnail.png`, `logo.png` or any png/jpg named like a preview/thumbnail/logo |
| `patchnotes` | optional | `[{ "version": "1.2.0", "date": "2026-11-23", "notes": ["..."] }]`, newest first. Without it, a `CHANGELOG.md` in the mod folder is read (`## 1.2.0 - date` / `## [1.2.0]` headings, `### Section` and `- ` bullets) |
| `bcc_hidden` | optional | `true` hides the mod from `/modlist` |

Images should be square (shown 56 px in the list, 144 px on the details page) and below `MaxImageKilobytes` (default 1024) - clients download each image once. The Steam Workshop preview picture is not stored locally, so ship the image inside the mod folder.

## Permissions Overview and Auto-Created Permissions - since 1.1.0

- **/permissions [filter|page|unused|used|open]** (window or chat) lists every permission that exists in the game - Better Colony Commands', every other mod's registered ones and everything found in `permissiongroups.json`/`permissionusers.json` - with its mod, description, the groups (shown with their role formatting) and number of players that have it, and marks unused ones. Only for `mods.scarabol.commands.permissions`; groups with the all-permission `""` (e.g. `god`) have it automatically. The help window shows its button only to those players.
- **Commands without a permission** get an auto-created one: `bcc.cmd.<command>` (other mods: `<modname>.cmd.<command>`, e.g. `pytoniaautomation.cmd.money`). It is **open to everyone as long as it is not assigned anywhere**. As soon as an admin assigns that permission - or a parent of it, e.g. `colonysurvival.cmd.debug` for all unchecked `/debug` commands - to a group or player, only those may use the command; this is enforced for other mods' and the game's commands too. **Tip:** the game doesn't check `/debug clearinventory`, `/debug clearstockpile` and a few other debug commands at all - assign `colonysurvival.cmd.debug` to your admin role to restrict them.

## Admin Configuration - since 1.1.0

**/bcconfig** (`mods.scarabol.commands.config`) edits every setting in a window, with an explanation per entry: role management (see above), `antigrief-config.json`, `bcc-settings.json` (Windows, /rtp, Economy, Mod list, Home points), `jail-config.json`, the chat line format and - with Pytonia Automation installed - its time based roles. Lists are comma separated. Changes are saved immediately (previous file kept as `.bak` where applicable) and logged. **Announcements** have their own page (also `/announcements` without arguments) (welcome message, interval, messages with On/Off, Edit, Up/Down, Send now, Delete, Add). Travel paths and the colony name blacklist stay managed by `/travel` and `blacklistedwords.json` + `/bcreload`.

## For Mod Developers - BccApi - since 1.1.0

Other mods can integrate without a hard dependency (all methods in `ColonyCommands.BccApi` use only primitive types and `Players.Player`, ideal for reflection):

```csharp
Type api = AppDomain.CurrentDomain.GetAssemblies()
    .Select(a => a.GetType("ColonyCommands.BccApi", false)).FirstOrDefault(t => t != null);
api?.GetMethod("RegisterCommandEx")?.Invoke(null, new object[] {
    "My Mod", "/mycommand", "What it does.", "mymod.mycommand",   // permission: null = auto-created, open to everyone
    "/mycommand {player} [amount]",
    new[] { "player", "amount?" }, new[] { "Target player", "How many" }, new[] { "/mc" } });
```

- Also: `RegisterCommand(mod, command, description, permission[, usage])`, `RegisterPermission(mod, permission, description)`, `CanUseCommand`, `HasOpenPermission`, economy (`IsEconomyEnabled`, `GetEconomyBackend`, `GetCurrencyName`, `FormatMoney`, `GetBalance`, `AddBalance`, `TryRemoveBalance`, `SetBalance`, `TryTransfer`), `ShowOutputWindow(player, title, lines)`, `UsesWindowFor`, `StripRichText`, `SafeName`, `FormatRole`.
- **Automatic discovery**: any static class named `*CommandRegistry` with a static `All` (or `Commands`) collection whose items have `CommandText` (or `Command`), `Description`, `Permission` (and optionally `Usage`) is read automatically - all Pytonia mods already work this way.
- **Settings in the configuration window** (API version 3, since 1.3.0): `RegisterSettingsSection(modName, key, title, file, Func<object> target, Action save, Func<string> info)` adds a section "<title> (<mod>)" to `/bcconfig`. The public fields of the object `target` returns are edited like BCC's own (bool, enum, int, long, float, double, string, `List<string>`, `List<int>`, `Dictionary<string,int>`, `Dictionary<string,double>`); a `[System.ComponentModel.Description]` on a field is shown below it. `save` is called after a change, `info` (may be null) returns a status line. Check `GetApiVersion() >= 3` or look the method up with its parameter types. Example: Pytonia Starter-Kit.
- The old way (writing into the private `ColonyCommands.HelpCommand.commandPermissionList` dictionary via reflection) keeps working.
- **Mods without any of that** (e.g. MapMod) are still listed: their chat command handler (`IChatCommand.TryDoCommand`) is read once and every `/command` text it compares with becomes a command of that mod, with the sentence of the mod's `modInfo.json` description that names the command as description. Registering through `BccApi` or a registry is better - it gives every command a description and usage.

## Self Test (server admins / developers)

Put a file `bcc-selftest.txt` into the world's `modconfigs` folder (`gamedata/savegames/<world>/modconfigs/`; one put into the world folder itself is moved there at start). 20 seconds after the world loaded, Better Colony Commands runs internal checks (including where its files are and the move into `modconfigs/` on a test folder), builds every window, executes each line of the file as a chat command of the server (output captured) and writes everything to `modconfigs/bcc-selftest-result.txt`; the request file is renamed to `bcc-selftest.done.txt`. Lines starting with `#` are comments. Test helpers: `!pvp` (player protection: real hits between two players at the spawn, in a claim and in the wilderness for every `PlayerProtection` mode, colonists, monsters, own hits - positions, health and settings are restored), `!respawn` (a foreign player kills colonists: free replacement at the banner, job taken over, none for an owner's own kill or with the option off - kills colonists of the test world), `!nametag <player>` (the player's name tag and when it is sent: styled once, unchanged not again, changed format, after joining, switched off), `!as <player> | <command>` (run as that player, also offline), `!ui <player> | <help|cmd /x|mods|mod <name>|perms|config|configsection <key>|settings>` (lists the window's elements and buttons), `!findcolony <name>`, `!ledger`, `!tradercoins`, `!addtradercoins <n>`, `!autosave`, `!quit`, `!audio [status|fire <source>|stop <source>|sim <x> <y> <z> <seconds> [source to fire]]` (`sim`: an imaginary listener at that position, every audio packet it would get is listed and checked against the registered clips).
Note: on a server started with network type LocalHost every player counts as RCON-authenticated and has all permissions - use a Steam network type to test permissions.

## All Commands

*(none)* means no permission of its own: the command uses an auto-created `bcc.cmd.<command>` permission that is open to everyone until you assign it to a group (see "Permissions Overview" above). Where a command has both a self and other-player variant, both permissions are listed.

### Anti-Grief & Moderation

| Command | Permission | Description |
|---|---|---|
| `/antigrief {grant\|revoke} {player}` | *(none)* | Grants or revokes a player's permission to build/dig in your banner area. |
| `/antigrief area {rangex rangez}` or `{rangexn rangexp rangezn rangezp}` | *(none)* | Sets a custom protection area independent of banners. |
| `/customarea` | *(none)* | Shows the protection area you're standing in, or the nearest one. |
| `/areashow` | `mods.scarabol.commands.areashow` | Toggles showing area job highlights from all players, not just your own. |
| `/graceperiod {minutes}` | `mods.scarabol.commands.antigrief.setgraceperiod` | Sets how long new joins are protected from grief punishment after server start. |
| `/colonycap [limit]` | *(none)* to view, `mods.scarabol.commands.colonycap` to change | Shows or sets the colonist-per-colony limit. |
| `/ban {player} {days} {reason}` | `mods.scarabol.commands.ban` | Bans a player - by SteamID or nickname, online or offline - and kicks them. |
| `/banlog` | `mods.scarabol.commands.ban` | Shows the ban history log. |
| `/kick {player}` | `mods.scarabol.commands.kick` | Kicks a player from the server. |
| `/mute {player} {minutes}` | `mods.scarabol.commands.mute` | Mutes a player's chat for a set duration. |
| `/unmute {player}` | `mods.scarabol.commands.mute` | Removes an active mute. |
| `/killplayer [player]` | `mods.scarabol.commands.killplayer` (`.self` to allow on yourself) | Kills the given player, or yourself if omitted. |
| `/killnpcs [player]` | `mods.scarabol.commands.killnpcs` (`.self` to allow on your own) | Kills all colonists (NPCs) belonging to the given player. |
| `/noflight {player}` | `mods.scarabol.commands.noflight` | Toggles disabling flight mode for a player. |
| `/purgebanner` | `mods.scarabol.purgebanner` | Removes the banner nearest to you; deletes the colony if it was the last one. |
| `/purgebanner colony` | `mods.scarabol.purgebanner` | Purges a whole colony at once. |
| `/purgebanner {player}` | `mods.scarabol.purgebanner` | Removes all banners/colony access for a player. |
| `/purgebanner all [range]` | `mods.scarabol.purgeallbanner` | Purges **all** banners within a range. Can be dangerous. |
| `/purgebanner days [age]` | `mods.scarabol.purgeallbanner` | Purges all banners of players inactive for at least `age` days. Can be dangerous. |
| `/inactive {days}` | `mods.scarabol.commands.inactive` | Lists players inactive for at least the given number of days. |
| `/god` | `mods.scarabol.commands.god` | Toggles your own super-permission, e.g. to try the regular player experience. |
| `/drain` | `mods.scarabol.commands.drain` | Drains a small lake/puddle, up to 5k blocks. |

### Colony & Banner

| Command | Permission | Description |
|---|---|---|
| `/bannername` | *(none)* | Shows the name/owner of the closest banner that isn't yours. |
| `/setcolonyname {new name}` | `mods.scarabol.commands.setcolonyname` | Renames the colony whose banner is closest to you, regardless of ownership. |
| `/list {player}` | `mods.scarabol.commands.listplayer` | Lists a player's colonies and last-seen time. |
| `/top [c\|colony\|p\|player] {score\|food\|colonists\|time\|item}` | *(none)* | Shows the top-10 leaderboard. `mods.scarabol.commands.hidefromtopcmd` hides a player/group from it. |
| `/mtop {score\|food\|colonists\|time\|item}` | *(none)* | Same as `/top`, but always includes your own rank even outside the top 10. |
| `/total {itemname}` | *(none)* | Shows the total amount of an item existing across the server. |

### Jail System

| Command | Permission | Description |
|---|---|---|
| `/setjail {x y z\|range}` | `mods.scarabol.commands.setjailposition` | Sets the jail location and size at your current position. |
| `/setjail visitor` | `mods.scarabol.commands.setjailposition` | Sets the jail visitor spot. |
| `/jail {player} [time] {reason}` | `mods.scarabol.commands.jail` | Sends a player to jail. |
| `/jailrelease {player}` | `mods.scarabol.commands.jail` | Releases a player from jail early. |
| `/jailrec [player]` | `mods.scarabol.commands.jail` | Shows jail history - everyone's (last 10), or one player's in full. |
| `/jailtime` | *(none)* | Shows your own remaining jail time. |
| `/jailvisit` (alias `/visitjail`) | *(none)* | Visits the jail as an observer. |
| `/jailleave` (alias `/leavejail`) | *(none)* | Returns from visiting the jail. |

### Chat & Roleplay

| Command | Permission | Description |
|---|---|---|
| `/rp on\|off` | *(none)* | Toggles your `[RP]` roleplay marker in chat. |
| `/rp` | *(none)* | Lists players currently roleplaying. |
| `/rpban {player} {duration}[m\|h\|d] {reason}` | `mods.scarabol.commands.roleplayban` | Bans a player from using `/rp`. |
| `/rpunban {player}` | `mods.scarabol.commands.roleplayban` | Lifts a roleplay ban. |
| `/whisper {player} {message}` (alias `/w`) | *(none)* | Sends a private message to a player. |
| `/bcreload` | `mods.scarabol.commands.bcreload` | Reloads this mod's config files live (see "Reloading Config" above). |

### Teleport & Travel

| Command | Permission | Description |
|---|---|---|
| `/tpa {player}` | `mods.scarabol.commands.tpa.self` | Sends a teleport request, expiring after 60 seconds. |
| `/tpaccept` | *(none)* | Accepts your pending teleport request; requester teleports to you after a 3s countdown. |
| `/tpadeny` | *(none)* | Denies your pending teleport request. |
| `/warp {player}` | `mods.scarabol.commands.warp.self` | Warps you to a player's position. |
| `/warp {player} {other}` | `mods.scarabol.commands.warp.player` | Warps a second player to the first player's position. |
| `/warpbanner [name]` | `mods.scarabol.commands.warp.banner.self` (own colonies) or `.warp.banner` (any colony) | Warps to your closest colony, or the one given by name - formatting and symbols in banner names are ignored (`Highrise-City3`). |
| `/warpspawn` | `mods.scarabol.commands.warp.spawn.self` | Warps you to the spawn point. |
| `/warpspawn {player}` | `mods.scarabol.commands.warp.spawn` | Warps another player to the spawn point. |
| `/warpplace {x} {y} {z}` | `mods.scarabol.commands.warp.place` | Warps you to a specific coordinate. |
| `/travel add\|remove ...` | `mods.scarabol.commands.travelpaths` | Manages fast-travel points players auto-warp through. |
| `/stuck` | *(none)* | Auto-warps you to spawn if you don't move for 1 minute. |
| `/sethome [name]`, `/home [name]`, `/delhome [name]` | *(none)* | Home points (limit per role, set on each role's page). |
| `/trust [player\|add\|remove\|list] [player]` | *(none)* | Who may build on your claims: "Manage Permission" window (also next to "Manage Owners" in the Colony tab), player view with all your claims, chat variants. |
| `/homes` | *(none)* | Your home points; opens the "My homes" window. |
| `/rtp` | *(none)*, `mods.scarabol.commands.rtp.nocooldown` skips the cooldown | Random teleport to a safe spot around you (server-defined range and cooldown). |

### Player Info & Utility

| Command | Permission | Description |
|---|---|---|
| `/help [filter\|page\|chat\|command]` | *(none)* | Opens the command window (only commands you may use, with details and execute); `/help chat` lists them in chat. |
| `/roletime` | *(none)* | Your online time, next role and time left, roles still ahead (next first). Only with Pytonia Automation. |
| `/roles` | *(none)* | All roles with their chat formatting. |
| `/achievements` | *(none)*; `enable`: `mods.scarabol.commands.achievements.enable` | Are Steam achievements still on for you, your colonies and this world? Admins: `/achievements enable {player\|all}` switches them back on (player, their colonies and co-owners). |
| `/modlist [page\|name]` | *(none)* | Installed mods with preview image, version, description and a details page. |
| `/bcui {exclude\|include\|list\|on\|off\|reset} [command]` | *(none)* | Choose which commands show their output in a window. |
| `/bcsettings` | *(none)* | Your personal window settings. |
| `/money [player]` | *(none)* | Your (or another player's) balance. With Pytonia Automation installed, its `/money` answers. |
| `/pay {player} {amount}` | *(none)* | Sends money to another player. |
| `/baltop [page]` | *(none)* | Richest players. |
| `/exchange {tomoney\|tocoins} {amount}` | *(none)* | Exchanges THE TRADER's Trader Coins (colony stockpile) and money. |
| `/groups {player}` | `mods.scarabol.commands.groups` | Lists a player's explicitly assigned permission group(s). |
| `/online [id]` | *(none)* | Lists online players; `id` adds an 8-digit hash usable in place of a name. |
| `/lastseen {player}` | *(none)* | Shows a player's last-seen time and total playtime. |
| `/serverpop` | *(none)* | Shows the current server population. |
| `/itemid` | *(none)* | Lists your inventory items and their item keys, for use with `/trade`/`/trash`. |
| `/trade {player} {item} {amount}` | `mods.scarabol.commands.trade` | Transfers items from your stockpile to another player's. |
| `/trash {item} {amount}` | *(none)* | Deletes items from your stockpile and inventory. |
| `/promote {group} {player}` | `permissions.setgroup.<group>` | Sets a player's permission group. |

### Admin & Server Tools

| Command | Permission | Description |
|---|---|---|
| `/permissions [filter\|page\|unused\|used\|open]` | `mods.scarabol.commands.permissions` | Every permission in the game, its mod, who has it, unused ones. |
| `/bcconfig` | `mods.scarabol.commands.config` | Admin configuration window for all settings. |
| `/audio [list\|tracks\|add\|remove\|move\|tp\|play\|stop\|on\|off\|set\|info\|show\|near\|edit] ...` | `mods.scarabol.commands.audio` | Audio sources: music and sounds placed in the world (window without arguments), markers with `/audio show`. |
| `/roletest [role\|end]` | `mods.scarabol.commands.config` (`end`: everyone in a test) | Tests a role for 2 minutes, then your own roles come back (also after a disconnect, server stop or crash). |
| `/addmoney`, `/removemoney`, `/setmoney {player} {amount}` | `mods.scarabol.commands.economy.admin` | Economy admin commands (answered by Pytonia Automation if installed). |
| `/spawnnpc {number}` | `mods.scarabol.commands.npcandbeds` | Spawns colonists at no food cost and no beds required (admin/test use). |
| `/beds {number}` | `mods.scarabol.commands.npcandbeds` | Places beds in a spiral around your banner (admin/test use). |
| `/announcements {add\|remove\|edit\|move\|enable\|disable\|interval} ...` | `mods.scarabol.commands.announcements.list` | Manages scheduled, rotating chat announcements. |
| `/war start [duration]` | *(none)*, requires an active colony with colonists | Enables consenting player/colony war mode (NPC PvP) for a duration. |
| `/war` | *(none)* | Lists players currently in war mode and their remaining time. |
| `/war end` | `mods.scarabol.commands.endwar` | Ends all currently active wars. |

## Installation

**This mod must be installed on the server!**

* download a compatible release ZIP or build from source code
* place the unzipped `BetterColonyCommands` folder inside your *Colony Survival/gamedata/mods/* directory
* the installed mod folder must contain `ColonyCommands.dll`, `modInfo.json`, `README.md`, `LICENSE`, `preview.png`, and the example JSON config files
* the config and data files are created in the world's `gamedata/savegames/<world>/modconfigs/` folder (see *Files* above) - copy an example file there without the `.example` part to use it

## Building

See [BUILDING.md](BUILDING.md).

**Pull requests welcome!**
