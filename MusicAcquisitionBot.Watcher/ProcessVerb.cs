using CommandLine;

namespace MusicAcquisitionBot.Watcher;

[Verb("process")]
public class ProcessVerb : Verb {
	[Value(0)] public required string File { get; set; }
	
	public async override Task<ExitCode> Execute(FileProcessor fileProcessor) {
		Console.WriteLine("Process verb");
		Console.WriteLine(File);

		var tagProvider = new PathTagProvider();
		Tags tags = tagProvider.GetTags(File);
		await fileProcessor.ProcessFile(File, tags);
		
		return ExitCode.Success;
	}
}
