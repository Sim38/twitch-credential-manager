public static class ConsoleResponse
{

    public static int SuccessMessage(string message)
    {
        Console.WriteLine(
            SerializationHelper.ToJson(new
            {
                success = true,
                message
            })
        );

        return (int)ExitCode.Success;
    }
    public static int SuccessData(object? data = null)
    {
        Console.WriteLine(
            SerializationHelper.ToJson(new
            {
                success = true,
                data
            })
        );

        return (int)ExitCode.Success;
    }

    public static int Error(
        ExitCode exitCode,
        string errorCode,
        string message)
    {
        Console.Error.WriteLine(
            SerializationHelper.ToJson(new
            {
                success = false,
                error = new
                {
                    code = errorCode,
                    message
                }
            })
        );

        return (int) exitCode;
    }
}