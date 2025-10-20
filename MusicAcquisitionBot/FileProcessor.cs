using Microsoft.Extensions.Options;

namespace MusicAcquisitionBot;

public class FileProcessor {
	private readonly ISubsonicApiClient _subsonic;
	private readonly Tagger _tagger;
	private readonly IOptions<Options> _options;

	public FileProcessor(ISubsonicApiClient subsonic, Tagger tagger, IOptions<Options> options) {
		_subsonic = subsonic;
		_tagger = tagger;
		_options = options;
	}
	
	public async Task ProcessFile(string path, Tags tags) {
		if (tags.Artist == null || tags.Title == null) {
			throw new ArgumentException("Artist and title are required.");
		}

		if (Path.GetExtension(path) != ".opus") {
			// TODO convert file to opus
		}
		
		await _tagger.TagFileAsync(path, tags);

		string libraryDirectory;
		if (tags.Album != null) {
			libraryDirectory = Path.Combine(tags.Artist, tags.Album);
		} else {
			libraryDirectory = tags.Artist;
		}
		
		string newPath = Path.Combine(_options.Value.LibraryPath, libraryDirectory, tags.Title + ".opus");
		File.Move(path, newPath);
		await _subsonic.ScanMediaLibrary();
	}
	
	public class Options {
		public string LibraryPath { get; set; }
	}
}
