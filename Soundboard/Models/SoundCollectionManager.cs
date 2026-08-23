using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soundboard.Models
{
    class SoundCollectionManager
    {
        private Dictionary<string, SoundCollection> SoundCollections { get; }
        public SoundCollectionManager()
        {
            SoundCollections = new Dictionary<string, SoundCollection>();
        }

        internal bool AddSoundCollection(string gSoundCollectionName)
        {
            if (string.IsNullOrWhiteSpace(gSoundCollectionName) || SoundCollections.ContainsKey(gSoundCollectionName))
                return false;
            SoundCollection tmp = new SoundCollection();
            SoundCollections.Add(gSoundCollectionName, tmp);
            return true;
        }

        internal bool RemoveSoundCollection(string? gSoundCollectionName)
        {

            if (string.IsNullOrWhiteSpace(gSoundCollectionName) || !SoundCollections.ContainsKey(gSoundCollectionName))
                return false;

            SoundCollections.Remove(gSoundCollectionName);
            return true;
        }

        internal SoundCollection? GetSoundCollection(string? gSoundCollectionName)
        {
            if (string.IsNullOrWhiteSpace(gSoundCollectionName) || !SoundCollections.ContainsKey(gSoundCollectionName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return null;
            return SoundCollections[gSoundCollectionName];
        }

        internal bool RenameSoundCollection(string? gOldName, string? gNewName)
        {
            if (string.IsNullOrWhiteSpace(gOldName) || string.IsNullOrWhiteSpace(gNewName) || !SoundCollections.ContainsKey(gOldName) || SoundCollections.ContainsKey(gNewName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return false;

            SoundCollections.Add(gNewName, SoundCollections[gOldName]);
            SoundCollections.Remove(gOldName);
            return true;
        }

        internal bool ContainsCollection(string gCollectionName)
        {
            if (!SoundCollections.ContainsKey(gCollectionName))
                return false;
            return true;
        }


    }
}
