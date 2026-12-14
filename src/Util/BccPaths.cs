using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Pipliz;

namespace ColonyCommands
{
	// Where Better Colony Commands keeps its files (since 1.3.0).
	//
	// Every config and data file of the mod is in gamedata/savegames/<world>/modconfigs/ - one folder for the
	// configs of all mods, so the world folder stays tidy (the mod folder itself is replaced by Workshop
	// updates, so nothing is ever kept there). Files of the game (permissiongroups.json, permissionusers.json,
	// worldconfig.json, ...) and their .bak copies stay where the game expects them.
	//
	// Up to 1.2.0 the files were loose in the world folder. The first time a path is asked for - before anything
	// reads a file - they are moved into modconfigs/, so that afterwards only modconfigs/ has them:
	//  - not in modconfigs/ yet          -> moved (can't be moved: copied, and the original is removed once the copy
	//                                       is verified; if removing fails, the next start removes it)
	//  - in modconfigs/, same content    -> already copied over: the old one is removed from the world folder
	//  - in modconfigs/, other content   -> modconfigs/ wins and is never overwritten, the old one is kept in
	//                                       modconfigs/migrated-old/ (nothing is ever deleted that isn't in modconfigs/)
	// Later starts find nothing to move. If a file can neither be moved nor copied, the mod keeps using the old
	// file for this run.
	public static class BccPaths
	{
		public const string FOLDER = "modconfigs";
		public const string MIGRATED_OLD = "migrated-old";

		// every file of Better Colony Commands that used to be in the world folder (each also with .bak and .tmp)
		public static readonly string[] LegacyFiles = {
			"antigrief-config.json",
			"announcements.json",
			"banned-players-log.json",
			"blacklistedwords.json",
			"chatcolors.json",
			"jail-config.json",
			"jail-log.json",
			"playeractivity.json",
			"roleplay-banned.json",
			"travelpaths.json",
			"war-permissions-to-restore.json",
			"bcc-audio.json",
			"bcc-economy.json",
			"bcc-homes.json",
			"bcc-moderation-log.json",
			"bcc-permissiongroups-backup.json",
			"bcc-playersettings.json",
			"bcc-roletests.json",
			"bcc-settings.json",
			"bcc-selftest.txt",
			"bcc-selftest.done.txt",
			"bcc-selftest-result.txt"
		};
		// folders of Better Colony Commands that used to be in the world folder (moved with everything inside)
		public static readonly string[] LegacyFolders = { "bcc-audio", "bcc-permission-backups" };
		static readonly string[] Suffixes = { "", ".bak", ".tmp" };

		public class MigrationResult
		{
			public readonly List<string> Moved = new List<string>();      // now in modconfigs/
			public readonly List<string> Copied = new List<string>();     // copied to modconfigs/, the original could not be removed (yet)
			public readonly List<string> Removed = new List<string>();    // was in modconfigs/ already with the same content: old one removed
			public readonly List<string> KeptOld = new List<string>();    // modconfigs/ had it already: old one in migrated-old/
			public readonly Dictionary<string, string> KeptAs = new Dictionary<string, string>();  // name -> where in modconfigs/ the old one is
			public readonly List<string> Errors = new List<string>();
			// files that are still used from the world folder (could neither be moved nor copied)
			public readonly HashSet<string> UseOldPlace = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			public int Count => Moved.Count + Copied.Count + Removed.Count + KeptOld.Count;
		}

		static readonly object sync = new object();
		static string migratedWorld;
		static MigrationResult lastMigration = new MigrationResult();

		// what the migration did at this start (empty on every start after the first)
		public static MigrationResult LastMigration => lastMigration;

		// (no world selected yet: throws like the paths before 1.3.0 did, instead of using a wrong folder)
		public static string WorldFolder => Path.Combine("gamedata", "savegames", ServerManager.WorldName);

		// gamedata/savegames/<world>/modconfigs - created if missing
		public static string ConfigFolder
		{
			get {
				EnsureMigrated();
				return Path.Combine(WorldFolder, FOLDER);
			}
		}

		// path of one of the mod's own files in modconfigs/
		public static string ConfigFile(string name)
		{
			string folder = ConfigFolder;
			if (lastMigration.UseOldPlace.Contains(name)) {
				return Path.Combine(WorldFolder, name);
			}
			return Path.Combine(folder, name);
		}

		// a file of the game itself in the world folder (permissiongroups.json, permissionusers.json, ...)
		public static string WorldFile(string name)
		{
			return Path.Combine(WorldFolder, name);
		}

		// a file of another mod that may not have moved to modconfigs/ yet: modconfigs/ first, then the old place
		public static string ForeignFile(string name)
		{
			string inConfigs = Path.Combine(WorldFolder, FOLDER, name);
			if (File.Exists(inConfigs)) {
				return inConfigs;
			}
			return Path.Combine(WorldFolder, name);
		}

		// how a file is named in chat, windows and the log: "modconfigs/bcc-settings.json"
		public static string Display(string name)
		{
			return FOLDER + "/" + name;
		}

		// moves the files of 1.2.0 and older into modconfigs/, once per start (and world)
		public static void EnsureMigrated()
		{
			string world = ServerManager.WorldName;
			if (string.IsNullOrEmpty(world)) {
				return;
			}
			lock (sync) {
				if (migratedWorld == world) {
					return;
				}
				// set first: a failing migration must not be repeated at every file access
				migratedWorld = world;
				string worldFolder = Path.Combine("gamedata", "savegames", world);
				lastMigration = Migrate(worldFolder);
				WriteLog(lastMigration, worldFolder);
			}
		}

		// the migration itself, for any world folder (the self test runs it on a test folder)
		public static MigrationResult Migrate(string worldFolder)
		{
			MigrationResult result = new MigrationResult();
			string target = Path.Combine(worldFolder, FOLDER);
			try {
				Directory.CreateDirectory(target);
			} catch (Exception e) {
				result.Errors.Add($"could not create {FOLDER}/ ({e.Message}) - the files stay in the world folder");
				foreach (string name in LegacyFiles) {
					foreach (string suffix in Suffixes) {
						result.UseOldPlace.Add(name + suffix);
					}
				}
				return result;
			}
			foreach (string name in LegacyFiles) {
				foreach (string suffix in Suffixes) {
					string file = name + suffix;
					MoveFile(Path.Combine(worldFolder, file), Path.Combine(target, file), file, target, result);
				}
			}
			foreach (string folder in LegacyFolders) {
				MoveFolder(Path.Combine(worldFolder, folder), Path.Combine(target, folder), folder, target, result);
			}
			return result;
		}

		static void MoveFile(string from, string to, string label, string target, MigrationResult result)
		{
			if (!File.Exists(from)) {
				return;
			}
			if (!File.Exists(to) && !Directory.Exists(to)) {
				try {
					File.Move(from, to);
					result.Moved.Add(label);
				} catch (Exception moveError) {
					try {
						File.Copy(from, to, false);
					} catch (Exception copyError) {
						result.UseOldPlace.Add(label);
						result.Errors.Add($"{label}: could neither be moved nor copied ({copyError.Message}) - still used from the world folder");
						return;
					}
					// the copy is there - remove the original, but only if the copy really is the same
					if (SameContent(from, to) && TryDelete(from, out string deleteError)) {
						result.Moved.Add(label);
					} else {
						result.Copied.Add(label);
						result.Errors.Add($"{label}: could not be moved ({moveError.Message}) - copied, the original stays in the world folder until the next start");
					}
				}
				return;
			}
			// modconfigs/ already has it with the same content (copied over earlier): the old one is not needed any more
			if (File.Exists(to) && SameContent(from, to)) {
				if (TryDelete(from, out string error)) {
					result.Removed.Add(label);
				} else {
					result.Errors.Add($"{label}: already in {FOLDER}/, the old one could not be removed from the world folder ({error})");
				}
				return;
			}
			// modconfigs/ has it with other content and wins - the old one is kept, never deleted, never written over the new one
			string keep = FreePath(Path.Combine(target, MIGRATED_OLD, label));
			try {
				Directory.CreateDirectory(Path.GetDirectoryName(keep));
				File.Move(from, keep);
				result.KeptOld.Add(label);
				result.KeptAs[label] = Path.GetRelativePath(target, keep).Replace('\\', '/');
			} catch (Exception e) {
				result.Errors.Add($"{label}: is in {FOLDER}/ and in the world folder, the old one could not be put into {FOLDER}/{MIGRATED_OLD}/ ({e.Message}) - {FOLDER}/{label} is used");
			}
		}

		static void MoveFolder(string from, string to, string label, string target, MigrationResult result)
		{
			if (!Directory.Exists(from)) {
				return;
			}
			if (!Directory.Exists(to) && !File.Exists(to)) {
				try {
					Directory.Move(from, to);
					result.Moved.Add(label + "/");
					return;
				} catch (Exception) {
					// e.g. a file inside is open - move file by file below
				}
			}
			// merge: every file on its own, files already in modconfigs/ are never overwritten
			foreach (string file in Directory.GetFiles(from, "*", SearchOption.AllDirectories)) {
				string relative = Path.GetRelativePath(from, file);
				string dest = Path.Combine(to, relative);
				try {
					Directory.CreateDirectory(Path.GetDirectoryName(dest));
				} catch (Exception e) {
					result.Errors.Add($"{label}/{relative.Replace('\\', '/')}: {e.Message}");
					continue;
				}
				MoveFile(file, dest, label + "/" + relative.Replace('\\', '/'), target, result);
			}
			DeleteEmptyFolders(from);
		}

		static void DeleteEmptyFolders(string folder)
		{
			try {
				foreach (string sub in Directory.GetDirectories(folder)) {
					DeleteEmptyFolders(sub);
				}
				if (Directory.GetFileSystemEntries(folder).Length == 0) {
					Directory.Delete(folder);
				}
			} catch (Exception) {
				// a folder that stays is harmless
			}
		}

		// byte by byte - only then may the old file go
		static bool SameContent(string a, string b)
		{
			try {
				if (new FileInfo(a).Length != new FileInfo(b).Length) {
					return false;
				}
				using (FileStream fa = new FileStream(a, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				using (FileStream fb = new FileStream(b, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
					byte[] ba = new byte[65536];
					byte[] bb = new byte[65536];
					while (true) {
						int na = fa.Read(ba, 0, ba.Length);
						if (na == 0) {
							return true;
						}
						int nb = 0;
						while (nb < na) {
							int n = fb.Read(bb, nb, na - nb);
							if (n == 0) {
								return false;
							}
							nb += n;
						}
						for (int i = 0; i < na; i++) {
							if (ba[i] != bb[i]) {
								return false;
							}
						}
					}
				}
			} catch (Exception) {
				return false;
			}
		}

		static bool TryDelete(string path, out string error)
		{
			try {
				File.Delete(path);
				error = null;
				return !File.Exists(path);
			} catch (Exception e) {
				error = e.Message;
				return false;
			}
		}

		// "a.json" -> "a.json", or "a-2.json", "a-3.json" ... if that name is taken already
		static string FreePath(string path)
		{
			if (!File.Exists(path) && !Directory.Exists(path)) {
				return path;
			}
			string dir = Path.GetDirectoryName(path);
			string stem = Path.GetFileNameWithoutExtension(path);
			string ext = Path.GetExtension(path);
			for (int i = 2; ; i++) {
				string candidate = Path.Combine(dir, $"{stem}-{i}{ext}");
				if (!File.Exists(candidate) && !Directory.Exists(candidate)) {
					return candidate;
				}
			}
		}

		static void WriteLog(MigrationResult result, string worldFolder)
		{
			string where = worldFolder.Replace('\\', '/') + "/" + FOLDER + "/";
			if (result.Count == 0 && result.Errors.Count == 0) {
				Log.Write($"Better Colony Commands: config and data files are in {where}");
				return;
			}
			List<string> moved = result.Moved.Concat(result.Copied).ToList();
			if (moved.Count > 0) {
				Log.Write($"Better Colony Commands: moved {moved.Count} file(s) from the world folder to {where} (one-time move of 1.3.0): {string.Join(", ", moved)}");
			}
			if (result.Removed.Count > 0) {
				Log.Write($"Better Colony Commands: removed {result.Removed.Count} old file(s) from the world folder that were already in {where} with the same content: {string.Join(", ", result.Removed)}");
			}
			foreach (string kept in result.KeptOld) {
				Log.WriteWarning($"Better Colony Commands: {kept} was in the world folder and in {FOLDER}/ - {FOLDER}/{kept} is used, the old one is kept as {FOLDER}/{result.KeptAs[kept]}");
			}
			foreach (string error in result.Errors) {
				Log.WriteWarning($"Better Colony Commands: moving to {FOLDER}/: {error}");
			}
		}
	}
}
