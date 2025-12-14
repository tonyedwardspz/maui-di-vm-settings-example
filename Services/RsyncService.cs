using Microsoft.Extensions.Options;
using MusicGrabber.Interfaces;
using MusicGrabber.Models;

namespace MusicGrabber.Services;

public class RsyncService: IRsyncService
{
    private readonly SshOptions _options;

    public RsyncService(IOptions<SshOptions> options)
    {
        _options = options.Value;
    }
}