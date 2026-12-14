using System;
using System.Collections.Generic;
using BlockEntities.Implementations;
using NPC;
using Pipliz;
using UnityEngine;

namespace ColonyCommands
{
	// Self test of the player protection (self test line "!pvp"): real hits through the game's Players.TakeHit and
	// NPCBase.OnHit (so every mod's OnPlayerHit / OnNPCHit runs) between two players placed at the spawn, in a claim and
	// in the wilderness, for every PlayerProtection mode, plus colonists, monsters and own hits.
	// Positions, health and the settings are put back afterwards.
	public static class ProtectionSelfTest
	{
		struct Place
		{
			public string Name;
			public Vector3 Pos;
			public bool Spawn, Claim;
		}

		public static List<string> Run()
		{
			List<string> r = new List<string>();
			ModConfig cfg = AntiGrief.config;
			if (cfg == null) {
				r.Add("FAIL anti-grief config not loaded");
				return r;
			}
			List<Players.Player> players = Owners();
			if (players.Count < 2) {
				r.Add("FAIL two players with a colony are needed");
				return r;
			}
			Players.Player a = players[0], b = players[1];
			EPlayerProtection savedMode = cfg.PlayerProtection;
			bool savedColonists = cfg.ProtectColonists;
			Vector3 aPos = a.PositionStanding, bPos = b.PositionStanding;
			float aHealth = a.Health, bHealth = b.Health;
			NPCBase npc = null;
			float npcHealth = 0f;
			try {
				r.Add($"players: {a.Name} (attacker), {b.Name} (target); SpawnProtectionRange {cfg.SpawnProtectionRange}, BannerProtectionRange {cfg.BannerProtectionRange}, default mode {savedMode}");
				Pipliz.Vector3Int spawnPoint = ServerManager.GetSpawnPoint().Position;
				Vector3 spawn = spawnPoint.Vector + Vector3.up;
				cfg.PlayerProtection = EPlayerProtection.SpawnAndClaims;
				if (!FindClaim(cfg, spawnPoint, out Vector3 claim, out string claimName) || !FindWild(spawnPoint, out Vector3 wild)) {
					r.Add("FAIL no claim outside the spawn area or no free wilderness found");
					return r;
				}
				r.Add($"places: spawn {new Pipliz.Vector3Int(spawn)}, claim {new Pipliz.Vector3Int(claim)} ({claimName}), wilderness {new Pipliz.Vector3Int(wild)}");
				Place[] places = {
					new Place { Name = "spawn", Pos = spawn, Spawn = true },
					new Place { Name = "claim", Pos = claim, Claim = true },
					new Place { Name = "wild", Pos = wild }
				};
				r.Add(Line(new ModConfig().PlayerProtection == EPlayerProtection.SpawnAndClaims && !new ModConfig().ProtectColonists,
					"defaults: SpawnAndClaims, ProtectColonists off"));

				foreach (EPlayerProtection mode in Enum.GetValues(typeof(EPlayerProtection))) {
					cfg.PlayerProtection = mode;
					bool spawnSafe = mode == EPlayerProtection.SpawnOnly || mode == EPlayerProtection.SpawnAndClaims;
					bool claimSafe = mode == EPlayerProtection.SpawnAndClaims || mode == EPlayerProtection.ClaimsOnly;
					int ok = 0, n = 0;
					List<string> wrong = new List<string>();
					foreach (Place at in places) {
						foreach (Place to in places) {
							bool blocked = (at.Spawn && spawnSafe) || (at.Claim && claimSafe) || (to.Spawn && spawnSafe) || (to.Claim && claimSafe);
							bool hurt = HitPlayer(a, at.Pos, b, to.Pos);
							n++;
							if (hurt != blocked) {
								ok++;
							} else {
								wrong.Add($"{at.Name}->{to.Name}: {(hurt ? "hurt" : "no damage")}");
							}
						}
					}
					r.Add(Line(ok == n, $"{mode}: {ok}/{n} player hits as expected (attacker -> target at spawn/claim/wilderness){(wrong.Count > 0 ? " - wrong: " + string.Join(", ", wrong) : "")}"));
				}

				cfg.PlayerProtection = EPlayerProtection.SpawnAndClaims;
				b.PositionStanding = spawn;
				b.Health = b.HealthMax;
				float before = b.Health;
				Players.TakeHit(b, 1f, null, ModLoader.OnHitData.EHitSourceType.Monster);
				r.Add(Line(b.Health < before, "a monster still hurts a player at the spawn"));
				before = b.Health;
				Players.TakeHit(b, 1f, b, ModLoader.OnHitData.EHitSourceType.Explosive);
				r.Add(Line(b.Health < before, "own hits still hurt there (own rocket blast)"));
				r.Add(Line(AntiGrief.IsHitByPlayer(ModLoader.OnHitData.EHitSourceType.Explosive), "a colonist killed by a player's rocket blast counts as killed by that player"));

				// colonists: a colonist standing in a claim
				npc = ColonistInClaim(out string npcClaim);
				if (npc == null) {
					r.Add("FAIL no colonist in a claim outside the spawn area found");
					return r;
				}
				npcHealth = npc.health;
				r.Add($"colonist #{npc.ID} at {npc.Position} ({npcClaim}), health {npcHealth}");
				a.PositionStanding = wild;
				cfg.ProtectColonists = false;
				r.Add(Line(HitColonist(npc, a), "ProtectColonists off: a player in the wilderness hurts a colonist in a claim"));
				cfg.ProtectColonists = true;
				r.Add(Line(!HitColonist(npc, a), "ProtectColonists on: a colonist in a claim takes no damage from a player outside"));
				cfg.PlayerProtection = EPlayerProtection.SpawnOnly;
				r.Add(Line(HitColonist(npc, a), "SpawnOnly: the colonist in the claim (not protected now) is hurt from the wilderness"));
				a.PositionStanding = spawn;
				r.Add(Line(!HitColonist(npc, a), "SpawnOnly: a player standing at the spawn hurts no colonist, also outside"));
				cfg.PlayerProtection = EPlayerProtection.None;
				r.Add(Line(HitColonist(npc, a), "None: the player at the spawn hurts the colonist again"));
				cfg.PlayerProtection = EPlayerProtection.SpawnAndClaims;
				float h = npc.health;
				npc.OnHit(1f, (Vector3?)null, null, ModLoader.OnHitData.EHitSourceType.Monster);
				r.Add(Line(npc.health < h, "a monster still hurts a protected colonist"));
			} catch (Exception e) {
				r.Add("FAIL exception: " + e.GetType().Name + ": " + e.Message);
			} finally {
				cfg.PlayerProtection = savedMode;
				cfg.ProtectColonists = savedColonists;
				a.PositionStanding = aPos;
				b.PositionStanding = bPos;
				a.Health = aHealth;
				b.Health = bHealth;
				if (npc != null && npc.IsValid) {
					npc.health = npcHealth;
				}
				r.Add("positions, health and settings restored");
			}
			return r;
		}

		// self test line "!respawn": a foreign player kills colonists (real lethal hits); kills a few colonists of the test world
		public static List<string> RunRespawn()
		{
			List<string> r = new List<string>();
			ModConfig cfg = AntiGrief.config;
			if (cfg == null) {
				r.Add("FAIL anti-grief config not loaded");
				return r;
			}
			bool savedRespawn = cfg.RespawnGriefedColonists, savedProtect = cfg.ProtectColonists;
			int savedJail = cfg.NpcKillsJailThreshold, savedKick = cfg.NpcKillsKickThreshold, savedBan = cfg.NpcKillsBanThreshold;
			Players.Player griefer = null;
			try {
				// no jail / kick / ban for the test kills
				cfg.NpcKillsJailThreshold = 0;
				cfg.NpcKillsKickThreshold = 0;
				cfg.NpcKillsBanThreshold = 0;
				cfg.ProtectColonists = false;
				cfg.RespawnGriefedColonists = true;
				r.Add(Line(new ModConfig().RespawnGriefedColonists, "default: RespawnGriefedColonists on"));
				// a colony with at least 3 colonists, one of them with a job, and a player who is no owner of it
				Colony colony = null;
				NPCBase worker = null;
				var e = ServerManager.ColonyTracker.ColonyGroupsByID.GetValueEnumerator();
				while (e.MoveNext() && colony == null) {
					ColonyGroup g = e.Current;
					for (int i = 0; g != null && i < g.Colonies.Count && colony == null; i++) {
						Colony c = g.Colonies.GetAt(i);
						if (c.Banners.Count == 0 || c.Followers.Count < 3 || c.ColonyGroup.Owners.Count == 0) {
							continue;
						}
						NPCBase w = c.Followers.Find(n => n != null && n.IsValid && n.Job != null && !(n.Job is Jobs.Implementations.LaborerJob));
						Players.Player p = Owners().Find(o => c.ColonyGroup.Owners.IndexOf(o) < 0 && !WarManager.IsWarEnabled(o));
						if (w != null && p != null) {
							colony = c;
							worker = w;
							griefer = p;
						}
					}
				}
				if (colony == null) {
					r.Add("FAIL no colony with a working colonist and a foreign player found");
					return r;
				}
				Jobs.IJob job = worker.Job;
				int count = colony.FollowerCount;
				int respawned = ColonistRespawn.Respawned, refilled = ColonistRespawn.JobsRefilled;
				r.Add($"colony {TextHelper.SafeName(colony.Name)} ({count} colonists), colonist #{worker.ID} with job {job.NPCType.GetLocalizedName("en-US")}, killed by {griefer.Name}");
				worker.OnHit(worker.health + 50f, (Vector3?)null, griefer, ModLoader.OnHitData.EHitSourceType.PlayerProjectile);
				r.Add(Line(!worker.IsValid && colony.FollowerCount == count - 1 && job.NPC == null, $"the colonist is dead, its job free ({colony.FollowerCount} colonists)"));
				ColonistRespawn.Update(); // what the next server update does
				NPCBase fresh = ColonistRespawn.LastNew;
				r.Add(Line(ColonistRespawn.Respawned == respawned + 1 && colony.FollowerCount == count, $"a new colonist came for free ({colony.FollowerCount} colonists again)"));
				r.Add(Line(fresh != null && fresh.IsValid && fresh.Colony == colony && fresh.Job == job && job.NPC == fresh && ColonistRespawn.JobsRefilled == refilled + 1,
					"it took over the job of the dead one"));
				BannerTracker.Banner banner = colony.GetClosestBanner(fresh.Position);
				r.Add(Line(banner != null && banner.Position == fresh.Position, $"it came at the banner ({fresh.Position})"));

				// an owner killing his own colonist: no replacement (not griefing)
				Players.Player owner = colony.ColonyGroup.Owners.GetAt(0);
				NPCBase own = colony.Followers.Find(n => n != null && n.IsValid && n != fresh);
				count = colony.FollowerCount;
				respawned = ColonistRespawn.Respawned;
				own.OnHit(own.health + 50f, (Vector3?)null, owner, ModLoader.OnHitData.EHitSourceType.PlayerProjectile);
				ColonistRespawn.Update();
				r.Add(Line(ColonistRespawn.Respawned == respawned && colony.FollowerCount == count - 1, "an owner killing an own colonist: no replacement"));

				// the option off
				cfg.RespawnGriefedColonists = false;
				NPCBase other = colony.Followers.Find(n => n != null && n.IsValid && n != fresh);
				count = colony.FollowerCount;
				other.OnHit(other.health + 50f, (Vector3?)null, griefer, ModLoader.OnHitData.EHitSourceType.Explosive);
				ColonistRespawn.Update();
				r.Add(Line(ColonistRespawn.Respawned == respawned && colony.FollowerCount == count - 1, "RespawnGriefedColonists off: no replacement"));
			} catch (Exception ex) {
				r.Add("FAIL exception: " + ex.GetType().Name + ": " + ex.Message);
			} finally {
				cfg.RespawnGriefedColonists = savedRespawn;
				cfg.ProtectColonists = savedProtect;
				cfg.NpcKillsJailThreshold = savedJail;
				cfg.NpcKillsKickThreshold = savedKick;
				cfg.NpcKillsBanThreshold = savedBan;
				if (griefer != null) {
					AntiGrief.KillCounter.Remove(griefer);
				}
				r.Add("settings and kill counter restored");
			}
			return r;
		}

		static string Line(bool ok, string text)
		{
			return (ok ? "PASS " : "FAIL ") + text;
		}

		// target at "to", attacker at "at": true if the hit took health
		static bool HitPlayer(Players.Player attacker, Vector3 at, Players.Player target, Vector3 to)
		{
			attacker.PositionStanding = at;
			target.PositionStanding = to;
			target.Health = target.HealthMax;
			float before = target.Health;
			Players.TakeHit(target, 1f, attacker, ModLoader.OnHitData.EHitSourceType.PlayerProjectile);
			return target.Health < before;
		}

		static bool HitColonist(NPCBase npc, Players.Player attacker)
		{
			float before = npc.health;
			npc.OnHit(0.5f, (Vector3?)null, attacker, ModLoader.OnHitData.EHitSourceType.PlayerProjectile);
			return npc.health < before;
		}

		static List<Players.Player> Owners()
		{
			List<Players.Player> list = new List<Players.Player>();
			var e = ServerManager.ColonyTracker.ColonyGroupsByID.GetValueEnumerator();
			while (e.MoveNext()) {
				ColonyGroup g = e.Current;
				for (int i = 0; g != null && i < g.Owners.Count; i++) {
					Players.Player p = g.Owners.GetAt(i);
					if (p != null && !list.Contains(p)) {
						list.Add(p);
					}
				}
			}
			return list;
		}

		static bool OutsideSpawn(ModConfig cfg, Pipliz.Vector3Int spawn, Pipliz.Vector3Int p)
		{
			return System.Math.Abs(p.x - spawn.x) > cfg.SpawnProtectionRange || System.Math.Abs(p.z - spawn.z) > cfg.SpawnProtectionRange;
		}

		// a banner outside the spawn area that counts as a claim (and not as spawn or custom area)
		static bool FindClaim(ModConfig cfg, Pipliz.Vector3Int spawn, out Vector3 claim, out string name)
		{
			var e = ServerManager.ColonyTracker.ColonyGroupsByID.GetValueEnumerator();
			while (e.MoveNext()) {
				ColonyGroup g = e.Current;
				for (int i = 0; g != null && i < g.Colonies.Count; i++) {
					Colony c = g.Colonies.GetAt(i);
					for (int j = 0; j < c.Banners.Count; j++) {
						Pipliz.Vector3Int p = c.Banners.GetAt(j).Position.Add(0, 1, 0);
						cfg.PlayerProtection = EPlayerProtection.SpawnOnly;
						bool spawnLike = AntiGrief.ProtectedAreaAt(p) != null;
						cfg.PlayerProtection = EPlayerProtection.ClaimsOnly;
						string area = AntiGrief.ProtectedAreaAt(p);
						cfg.PlayerProtection = EPlayerProtection.SpawnAndClaims;
						if (!spawnLike && area != null && OutsideSpawn(cfg, spawn, p)) {
							claim = p.Vector;
							name = area;
							return true;
						}
					}
				}
			}
			claim = default;
			name = null;
			return false;
		}

		// a spot with no protection at all (outside spawn, claims and custom areas)
		static bool FindWild(Pipliz.Vector3Int spawn, out Vector3 wild)
		{
			ModConfig cfg = AntiGrief.config;
			int step = System.Math.Max(16, cfg.BannerProtectionRange / 2);
			for (int k = 1; k <= 400; k++) {
				int ring = System.Math.Max(0, cfg.SpawnProtectionRange) + k * step;
				foreach (Pipliz.Vector3Int d in new[] { new Pipliz.Vector3Int(ring, 0, 0), new Pipliz.Vector3Int(-ring, 0, 0), new Pipliz.Vector3Int(0, 0, ring), new Pipliz.Vector3Int(0, 0, -ring),
					new Pipliz.Vector3Int(ring, 0, ring), new Pipliz.Vector3Int(-ring, 0, -ring) }) {
					Pipliz.Vector3Int p = spawn + d;
					if (AntiGrief.ProtectedAreaAt(p) == null) {
						wild = p.Vector + Vector3.up;
						return true;
					}
				}
			}
			wild = default;
			return false;
		}

		// a colonist (health above 5) standing in a claim outside the spawn area
		static NPCBase ColonistInClaim(out string claim)
		{
			ModConfig cfg = AntiGrief.config;
			Pipliz.Vector3Int spawn = ServerManager.GetSpawnPoint().Position;
			var e = ServerManager.ColonyTracker.ColonyGroupsByID.GetValueEnumerator();
			while (e.MoveNext()) {
				ColonyGroup g = e.Current;
				for (int i = 0; g != null && i < g.Colonies.Count; i++) {
					Colony c = g.Colonies.GetAt(i);
					foreach (NPCBase n in c.Followers) {
						if (n == null || !n.IsValid || n.health <= 5f || !OutsideSpawn(cfg, spawn, n.Position)) {
							continue;
						}
						cfg.PlayerProtection = EPlayerProtection.ClaimsOnly;
						claim = AntiGrief.ProtectedAreaAt(n.Position);
						cfg.PlayerProtection = EPlayerProtection.SpawnOnly;
						bool spawnLike = AntiGrief.ProtectedAreaAt(n.Position) != null;
						cfg.PlayerProtection = EPlayerProtection.SpawnAndClaims;
						if (claim != null && !spawnLike) {
							return n;
						}
					}
				}
			}
			claim = null;
			return null;
		}
	}
}
