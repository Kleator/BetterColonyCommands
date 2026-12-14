using System.Collections.Generic;
using BlockEntities.Implementations;
using Jobs;
using Jobs.Implementations;
using NPC;
using Pipliz;

namespace ColonyCommands
{
	// A colonist killed by a foreign player (a kill that counts for jail / kick / ban: not by an owner of the colony, not
	// in a war both sides started) comes back for free at the closest banner of its colony, and takes over the job it had,
	// if that job is still free - griefing does not weaken the colony (config.RespawnGriefedColonists).
	//
	// Order in the game: NPCBase.OnHit -> OnNPCHit (AntiGrief marks the lethal hit) -> OnDeath -> OnNPCDied2 (job and colony
	// still set: remembered here) -> the job is freed (ClearJob). The new colonist is made in the next update, the way the
	// game recruits (Colony.AddLaborer) and fills a job (JobFinder.TryFillJob: job.SetNPC + npc.TakeJob), only without meals.
	public static class ColonistRespawn
	{
		class Respawn
		{
			public Colony Colony;
			public IJob Job;
			public Pipliz.Vector3Int Position;
			public Players.Player Killer;
			public string NPCName;
		}

		static readonly Dictionary<NPCBase, Players.Player> markedKills = new Dictionary<NPCBase, Players.Player>();
		static readonly List<Respawn> queue = new List<Respawn>();

		// self test
		public static int Respawned { get; private set; }
		public static int JobsRefilled { get; private set; }
		public static NPCBase LastNew { get; private set; }

		// AntiGrief.OnNPCHit: this hit kills the colonist and counts as griefing
		public static void MarkKilledBy(NPCBase npc, Players.Player killer)
		{
			if (AntiGrief.config != null && AntiGrief.config.RespawnGriefedColonists && npc != null && killer != null) {
				markedKills[npc] = killer;
			}
		}

		// IOnNPCDied2: still has its colony and job here
		public static void OnNPCDied(NPCBase npc)
		{
			if (npc == null || !markedKills.TryGetValue(npc, out Players.Player killer)) {
				return;
			}
			markedKills.Remove(npc);
			if (npc.Colony == null) {
				return;
			}
			IJob job = npc.Job;
			queue.Add(new Respawn {
				Colony = npc.Colony,
				Job = job is LaborerJob ? null : job,
				Position = npc.Position,
				Killer = killer,
				NPCName = npc.Name
			});
		}

		// IOnUpdate: the colonists that died since the last update come back
		public static void Update()
		{
			markedKills.Clear(); // a marked hit that did not kill (another mod took the damage away) is forgotten
			if (queue.Count == 0) {
				return;
			}
			List<Respawn> now = new List<Respawn>(queue);
			queue.Clear();
			foreach (Respawn r in now) {
				try {
					Bring(r);
				} catch (System.Exception e) {
					Log.WriteException("Better Colony Commands: could not bring back a killed colonist", e);
				}
			}
		}

		static void Bring(Respawn r)
		{
			Colony colony = r.Colony;
			if (colony == null || colony.Banners.Count == 0 || colony.ColonyGroup == null) {
				return; // the colony is gone
			}
			BannerTracker.Banner banner = colony.GetClosestBanner(r.Position);
			if (banner == null) {
				return;
			}
			NPCBase npc = colony.AddLaborer(banner.Position);
			if (npc == null || !npc.IsValid) {
				return;
			}
			Respawned++;
			LastNew = npc;
			string jobText = "";
			if (r.Job != null && r.Job.IsValid && r.Job.NPC == null && r.Job.Owner == colony) {
				r.Job.SetNPC(npc);
				npc.TakeJob(r.Job);
				JobsRefilled++;
				jobText = $" and took over its job ({r.Job.NPCType.GetLocalizedName("en-US")})";
			}
			string colonyName = TextHelper.SafeName(colony.Name ?? "?");
			Log.Write($"AntiGrief: colonist '{r.NPCName}' of {colonyName} killed by {r.Killer?.Name} - a new colonist came at the banner {banner.Position}{jobText}");
			for (int i = 0; i < colony.ColonyGroup.Owners.Count; i++) {
				Players.Player owner = colony.ColonyGroup.Owners.GetAt(i);
				if (owner != null && owner.ConnectionState == Players.EConnectionState.Connected) {
					BccChat.Send(owner, $"<color=yellow>A colonist of {colonyName} was killed by {ChatColors.GetDisplayName(r.Killer)} - a new one came to the banner for free{(jobText.Length > 0 ? " and took over the job" : "")}.</color>");
				}
			}
		}
	}
}
