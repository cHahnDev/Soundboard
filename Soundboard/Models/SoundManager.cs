using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soundboard.Models
{
    class SoundManager
    {
        private Dictionary<string, Sound> Sounds { get; }
        public SoundManager()
        {
            Sounds = new Dictionary<string, Sound>();
        }

        internal bool AddSound(Sound gSound, string gSoundName)
        {
            if (gSound == null || string.IsNullOrWhiteSpace(gSoundName) ||Sounds.ContainsKey(gSoundName))
                return false;

            Sounds.Add(gSoundName, gSound);
            return true;
        }

        internal bool RemoveSound(string? gSoundName)
        {
            
            if (string.IsNullOrWhiteSpace(gSoundName) || !Sounds.ContainsKey(gSoundName))
                return false;

            Sounds.Remove(gSoundName);
            return true;
        }

        internal Sound? GetSound(string? gSoundName)
        {
            if (string.IsNullOrWhiteSpace(gSoundName) || !Sounds.ContainsKey(gSoundName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return null;
            return Sounds[gSoundName];
        }

        internal bool RenameSound(string? gOldName, string? gNewName)
        {
            if (string.IsNullOrWhiteSpace(gOldName) || string.IsNullOrWhiteSpace(gNewName) || !Sounds.ContainsKey(gOldName) || Sounds.ContainsKey(gNewName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return false;
            
            Sounds.Add(gNewName, Sounds[gOldName]);
            Sounds.Remove(gOldName);
            return true;
        }

    }
}
