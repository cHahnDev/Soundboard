using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Soundboard.Enumerations;

namespace Soundboard.Models
{
    class Sound
    {
        internal string? Description { get; private set; }
        internal string Path { get; private set; }

        internal Sound(string gPath)
        {
            if (string.IsNullOrWhiteSpace(gPath))
            {
                // 2Do: ErrorMessage ...
                throw new ArgumentException("Der Soundpfad darf nicht leer sein.");
            }
            Path = gPath;
        }

        internal bool UpdatePath(string gPath)
        {
            if(string.IsNullOrWhiteSpace(gPath))
                return false;
            this.Path = gPath;
            return true;
        }

        internal bool UpdateDescription(string? gDescription)
        {
            if (gDescription == null || string.IsNullOrWhiteSpace(gDescription))
                return false;
            this.Description = gDescription;
            return true;
        }
    }
}
