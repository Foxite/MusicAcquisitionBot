using CommandLine;
using Microsoft.Extensions.Options;
using MusicAcquisitionBot;
using MusicAcquisitionBot.Watcher;

Type[] verbTypes = {
	typeof(WatchVerb),
	typeof(ProcessVerb),
};

var parser = new Parser(settings => {
	
});

ParserResult<object>? result = parser.ParseArguments(args, verbTypes);
if (result.Errors.Any()) {
	foreach (Error error in result.Errors) { 
		Console.WriteLine(error.ToString());
	}
	return (int) ExitCode.ParseError;
}

// TODO get from options
var subsonicOptions = new SubsonicApiClient.Options {
	ApiServer = "https://subsonic.foxite.me",
	Username = "updater",
	Password = "password",
};
var processorOptions = new FileProcessor.Options() {
	LibraryPath = "/tmp/MusicAcquisitionBot",
};

ISubsonicApiClient subsonic;
bool testMode = true;
if (testMode) {
	subsonic = new TestSubsonicClient();
} else {
	subsonic = new SubsonicApiClient(new OptionsWrapper<SubsonicApiClient.Options>(subsonicOptions), new HttpClient());
}

var fileProcessor = new FileProcessor(subsonic, new Tagger(), new OptionsWrapper<FileProcessor.Options>(processorOptions));

return (int) await ((Verb) result.Value).Execute(fileProcessor);
