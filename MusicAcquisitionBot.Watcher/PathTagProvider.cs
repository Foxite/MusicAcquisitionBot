namespace MusicAcquisitionBot.Watcher;

public class PathTagProvider {
	/// <summary>
	/// Path is relative to the base directory.
	/// </summary>
	public Tags GetTags(string path) {
		var tags = new Tags();
		
		string[] pathSegments = path.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);
		tags.Title = Path.GetFileNameWithoutExtension(pathSegments[^1]);
		if (pathSegments.Length >= 2) {
			tags.Artist = pathSegments[0];
		}

		if (pathSegments.Length >= 3) {
			tags.Album = pathSegments[1];
		}

		if (pathSegments.Length > 3) {
			// TODO log a warning to some kind of logger that will output messages to the user.
			// Store in a context object maybe.
		}

		return tags;
	}
}
