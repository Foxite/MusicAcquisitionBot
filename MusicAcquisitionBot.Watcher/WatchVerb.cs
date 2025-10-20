using CommandLine;

namespace MusicAcquisitionBot.Watcher;

[Verb("watch")]
public class WatchVerb : Verb {
	[Value(0)] public required IEnumerable<string> Directory { get; set; }
	
	public override Task<ExitCode> Execute(FileProcessor fileProcessor) {
		Console.WriteLine("Watch verb");
		foreach (string dir in Directory) {
			Console.WriteLine(dir);
		}
		return Task.FromResult(ExitCode.Success);
	}
}
