using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soundboard.Models
{
    class Record
    {
        internal string SongName { get; }
        internal string? SongDescription { get; }
        internal string SongPath { get; }

        internal Record(string gSongName, string gSongPath, string? gSongDescription = null)
        {
            this.SongName = gSongName;
            this.SongDescription = gSongDescription;
            this.SongPath = gSongPath;
        }
    }
}
