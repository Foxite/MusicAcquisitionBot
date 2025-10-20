namespace MusicAcquisitionBot.Watcher;

public abstract class Verb {
	public abstract Task<ExitCode> Execute(FileProcessor fileProcessor);
}
