static class LogLine
{
    public static string Message(string logLine)
    {
        var array = logLine.Split(":");
        return array[1].Trim();
    }

    public static string LogLevel(string logLine)
    {
        var array = logLine.Split(":");
        string text;
        text = array[0].Replace("[","");
        text = text.Replace("]","");
        return text.ToLower();
    }

    public static string Reformat(string logLine)
    {
        return $"{Message(logLine)} ({LogLevel(logLine)})";
    }
}
