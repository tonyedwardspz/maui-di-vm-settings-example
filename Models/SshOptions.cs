namespace MusicGrabber.Models;

public sealed class SshOptions
{
    public string User { get; init; } = "";
    public int Port { get; init; } = 22;
}