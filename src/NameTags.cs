using System;
using System.Collections.Generic;
using Pipliz;
using Shared.Networking;

namespace ColonyCommands
{
	// The name above a player's head (what other players see) with the role tag of the chat line and the RP marker -
	// chatcolors.json "NameTagFormat" (default "{rolename:top} {name} {rp}" - "[Owner] Kleator"), empty = the chat line
	// "Format" without {message} (ChatColors.RenderNameTag).
	// "NameTags": false leaves the game's plain names.
	// Plain text only: the client shows the name tag without rich text (seen in the game 12/2026 - "<color=red>" came out
	// as text), so tags and colors are removed and only their text is sent: "[Owner] Kleator".
	//
	// How the game does it: every client keeps a table player id -> name (ClientMessageType.SetNetworkedName). A joining
	// player gets the names of everybody connected (RequestWorld -> Players.SendNames), and right after that his client
	// sends his Steam name, which the server passes on to all others (ServerMessageType.SetName). A client puts the name
	// above a player once, when it gets that player's first position (NetworkBody.hasName) - it stays until that body
	// goes away (the player left, or was out of sight: more than 150 blocks away for 5 seconds).
	//
	// So BCC sends its names into the same table:
	//  - to a joining player right after the game's list (OnPlayerConnectedLate runs in the same step, after SendNames)
	//  - a joining player's own name to everybody before his first position goes out (OnPlayerMoved2 runs just before
	//    the game sends it) and again 1 and 5 seconds after joining - after the game's Steam name packet
	//  - every few seconds the names that changed (roles, colors, format, RP): a client shows the new one the next time
	//    that player comes into sight.
	public static class NameTags
	{
		const double CheckSeconds = 2.0;
		static readonly double[] ResendAfterJoin = { 1.0, 5.0 };

		// what every client has in its table for a player (short id); missing = the game's plain name
		static readonly Dictionary<int, string> sent = new Dictionary<int, string>();
		// players that joined a moment ago: join time and how many of the resends are done
		static readonly Dictionary<int, (DateTime at, int done)> joined = new Dictionary<int, (DateTime, int)>();
		static readonly HashSet<int> moved = new HashSet<int>();
		static DateTime nextCheck = DateTime.MinValue;

		// test hook: gets (about, text, to - null = everybody) instead of the network
		internal static Action<Players.Player, string, Players.Player> SendOverride;
		public static int Sent;

		public static bool Enabled => ChatColors.NameTags;

		static readonly System.Text.RegularExpressions.Regex MultipleSpaces = new System.Text.RegularExpressions.Regex(" {2,}");

		// the text the name tag of this player should show
		public static string TagOf(Players.Player player)
		{
			if (player == null) {
				return "";
			}
			if (!ChatColors.NameTags) {
				return player.Name;
			}
			try {
				string tag = MultipleSpaces.Replace(TextHelper.StripRichText(ChatColors.RenderNameTag(player)), " ").Trim();
				return tag.Length == 0 ? player.Name : tag;
			} catch (Exception e) {
				Log.WriteWarning($"Better Colony Commands: name tag of {player.Name} not built: {e.Message}");
				return player.Name;
			}
		}

		// after a change of the configuration: compare at the next update
		public static void CheckSoon()
		{
			nextCheck = DateTime.MinValue;
		}

		public static void OnPlayerConnectedLate(Players.Player player)
		{
			if (player == null) {
				return;
			}
			int id = player.ID.ID.ID;
			// the game has just sent this client everybody's plain name: put ours over it
			List<(Players.Player, string)> names = new List<(Players.Player, string)>();
			foreach (Players.Player other in Players.ConnectedPlayers) {
				string tag = TagOf(other);
				if (tag != other.Name) {
					names.Add((other, tag));
				}
			}
			SendTo(player, names);
			// the other clients get his plain name from the game a moment later - his own goes out after that
			sent.Remove(id);
			moved.Remove(id);
			joined[id] = (DateTime.UtcNow, 0);
		}

		public static void OnPlayerMoved(Players.Player player)
		{
			if (player == null) {
				return;
			}
			int id = player.ID.ID.ID;
			if (joined.ContainsKey(id) && moved.Add(id)) {
				Broadcast(player, true);
			}
		}

		public static void OnPlayerDisconnected(Players.Player player)
		{
			if (player == null) {
				return;
			}
			int id = player.ID.ID.ID;
			sent.Remove(id);
			joined.Remove(id);
			moved.Remove(id);
		}

		public static void Update()
		{
			DateTime now = DateTime.UtcNow;
			if (joined.Count > 0) {
				List<int> finished = null;
				foreach (KeyValuePair<int, (DateTime at, int done)> kvp in new List<KeyValuePair<int, (DateTime, int)>>(joined)) {
					(DateTime at, int done) = kvp.Value;
					if (done >= ResendAfterJoin.Length || (now - at).TotalSeconds < ResendAfterJoin[done]) {
						continue;
					}
					Players.Player p = FindConnected(kvp.Key);
					if (p != null) {
						Broadcast(p, true);
					}
					if (p == null || done + 1 >= ResendAfterJoin.Length) {
						(finished = finished ?? new List<int>()).Add(kvp.Key);
					} else {
						joined[kvp.Key] = (at, done + 1);
					}
				}
				if (finished != null) {
					foreach (int id in finished) {
						joined.Remove(id);
					}
				}
			}
			if (now < nextCheck) {
				return;
			}
			nextCheck = now.AddSeconds(CheckSeconds);
			foreach (Players.Player p in Players.ConnectedPlayers) {
				if (!joined.ContainsKey(p.ID.ID.ID)) {
					Broadcast(p, false);
				}
			}
		}

		// sends the player's tag to everybody if it differs from what the clients have (force: also if it looks the
		// same - the game may just have put the plain name over it)
		internal static void Broadcast(Players.Player player, bool force)
		{
			int id = player.ID.ID.ID;
			string tag = TagOf(player);
			bool known = sent.TryGetValue(id, out string have);
			if (!known) {
				have = player.Name;
			}
			if (have == tag && (!force || tag == player.Name)) {
				sent[id] = tag;
				return;
			}
			sent[id] = tag;
			Send(player, tag, null);
		}

		static void SendTo(Players.Player to, List<(Players.Player about, string text)> names)
		{
			if (names.Count == 0) {
				return;
			}
			if (SendOverride != null) {
				foreach ((Players.Player about, string text) in names) {
					SendOverride(about, text, to);
				}
				return;
			}
			using (ByteBuilder b = ByteBuilder.Get()) {
				b.Write(ClientMessageType.SetNetworkedName);
				foreach ((Players.Player about, string text) in names) {
					b.WriteVariable(about.ID.ID.ID);
					b.Write(text);
				}
				NetworkWrapper.SendShared(b, to);
			}
			Sent += names.Count;
		}

		static void Send(Players.Player about, string text, Players.Player to)
		{
			if (SendOverride != null) {
				SendOverride(about, text, to);
				return;
			}
			using (ByteBuilder b = ByteBuilder.Get()) {
				b.Write(ClientMessageType.SetNetworkedName);
				b.WriteVariable(about.ID.ID.ID);
				b.Write(text);
				if (to == null) {
					Players.SendToAll(b);
				} else {
					NetworkWrapper.SendShared(b, to);
				}
			}
			Sent++;
		}

		static Players.Player FindConnected(int id)
		{
			foreach (Players.Player p in Players.ConnectedPlayers) {
				if (p.ID.ID.ID == id) {
					return p;
				}
			}
			return null;
		}

		// for the self test: forget everything about this player
		internal static void Forget(Players.Player player)
		{
			OnPlayerDisconnected(player);
		}

		internal static bool HasSent(Players.Player player, out string text)
		{
			return sent.TryGetValue(player.ID.ID.ID, out text);
		}
	}
}
