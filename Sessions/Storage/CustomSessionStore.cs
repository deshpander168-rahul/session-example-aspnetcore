public class CustomSessionStore
{
    public Dictionary<string, Dictionary<string, byte[]>> Sessions
    {
        get;
    } = new();
}