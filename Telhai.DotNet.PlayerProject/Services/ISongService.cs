using System.Collections.Generic;

namespace Telhai.DotNet.PlayerProject.Services
{
    /// <summary>
    /// Interface for song data services.
    /// </summary>
    public interface ISongService
    {
        List<Song> GenerateSongs(int count);
    }
}
