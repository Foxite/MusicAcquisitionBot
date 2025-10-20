using CliWrap;

namespace MusicAcquisitionBot;

public class Tagger {
	public async Task TagFileAsync(string path, Tags tags) {
		Command cli = Cli.Wrap("opustags")
			.WithArguments(arguments => {
				var dict = new Dictionary<string, string?> {
					{ "title",  tags.Title },
					{ "artist", tags.Artist },
					{ "album",  tags.Album },
					{ "year",   tags.Year },
				};

				foreach ((string key, string? value) in dict) {
					if (value == null) {
						continue;
					}
					
					arguments.Add(new[] { "--set", $"{key}={value}" });
				}

				if (tags.CoverArtPath != null) {
					arguments.Add(new[] { "--set-cover", tags.CoverArtPath });
				}
				
				arguments.Add(new[] {"-i", path});
			})
			.WithValidation(CommandResultValidation.ZeroExitCode);

		await cli.ExecuteAsync();
	}
}
