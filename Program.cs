using CommandLine;

using RB3toCON.Init;
using RB3toCON.Internals;
using RB3toCON.Resources;

var parser = new Parser(configuration => configuration.HelpWriter = null);
var result = parser.ParseArguments<ArgumentParserOptions>(args);

try
{
  await result.WithParsedAsync(Init.AsyncParsedFallback);
  result.WithNotParsed(errors => Init.NotParsedFallback(args, errors));
}
catch (Exception e)
{
  Init.ExceptionsFallback(e);
}

