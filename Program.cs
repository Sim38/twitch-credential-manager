try{
    await ArgumentParser.Parse(args);
} 
catch (HttpRequestException e)
{
    Console.Error.WriteLine(e.Message);
    Environment.ExitCode = (int) ExitCode.AuthenticationError;
    return;
}
catch (Exception e)
{
    Console.Error.WriteLine(e.Message);
    Environment.ExitCode = (int) ExitCode.GeneralError;
    return;
}