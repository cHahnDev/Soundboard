using Soundboard.Enumerations;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Soundboard.Models
{
    class SoundCollection
    {
        private Dictionary<string, Sound> Sounds { get; }
        private Dictionary<Hotkeys, string> HotkeySoundConnections { get; }
        public SoundCollection()
        {
            Sounds = new Dictionary<string, Sound>();
            HotkeySoundConnections = new Dictionary<Hotkeys, string>();
        }

        internal bool AddSound(Sound gSound, string gSoundName, Hotkeys? gHotKey)
        {
            if ( (gHotKey != null && HotkeySoundConnections.ContainsKey((Hotkeys)gHotKey)) || string.IsNullOrWhiteSpace(gSoundName) ||Sounds.ContainsKey(gSoundName))
                return false;

            Sounds.Add(gSoundName, gSound);

            if (gHotKey != null)
            {

                HotkeySoundConnections.Add((Hotkeys)gHotKey, gSoundName);
            }
            
            
            return true;
        }

        internal bool RemoveSound(string gSoundName)
        {
            if (string.IsNullOrWhiteSpace(gSoundName) || !Sounds.ContainsKey(gSoundName))
                return false;

            Hotkeys? tmp = null;
            foreach(var x in HotkeySoundConnections)
            {
                if (gSoundName.Equals(x.Value)){
                    tmp = x.Key;
                    break;
                }
            }
            if (tmp != null)
                HotkeySoundConnections.Remove((Hotkeys)tmp);

            Sounds.Remove(gSoundName); 
            return true;
        }

        internal Sound? GetSound(string gSoundName)
        {
            if (string.IsNullOrWhiteSpace(gSoundName) || !Sounds.ContainsKey(gSoundName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return null;
            return Sounds[gSoundName];
        }

        internal bool RenameSound(string gOldName, string gNewName)
        {
            if (string.IsNullOrWhiteSpace(gOldName) || string.IsNullOrWhiteSpace(gNewName) || !Sounds.ContainsKey(gOldName) || Sounds.ContainsKey(gNewName))
                //2Do: ErrorMessage muss noch an das zu erstrelltes UI-PopUP gesendet werden.
                return false;
            
            Sounds.Add(gNewName, Sounds[gOldName]);
            Sounds.Remove(gOldName);
            Hotkeys? tmp = null;
            foreach (var x in HotkeySoundConnections)
            {
                if (gOldName.Equals(x.Value))
                {
                    tmp = x.Key;
                    break;
                }
            }
            if(tmp != null)
            {
                HotkeySoundConnections.Remove((Hotkeys)tmp);
                HotkeySoundConnections.Add((Hotkeys)tmp, gNewName);
            }
            return true;
        }

        internal bool UpdateHotkey(Hotkeys? gNewHotKey, string gSoundName)
        {
            if (string.IsNullOrWhiteSpace(gSoundName) || !Sounds.ContainsKey(gSoundName))
                return false;

            Hotkeys? tmpOld = null;

            foreach (var x in HotkeySoundConnections)
            {
                if (gSoundName.Equals(x.Value))
                {
                    tmpOld = x.Key;
                    break;
                }
            }

            // Hotkey entfernen
            if (gNewHotKey == null)
            {
                if (tmpOld != null)
                    HotkeySoundConnections.Remove((Hotkeys)tmpOld);

                return true;
            }

            // Neuer Hotkey ist bereits vergeben
            if (HotkeySoundConnections.ContainsKey((Hotkeys)gNewHotKey))
            {
                if (HotkeySoundConnections[(Hotkeys)gNewHotKey].Equals(gSoundName))
                    return true;

                return false;
            }

            // Sound hatte noch keinen Hotkey
            if (tmpOld == null)
            {
                HotkeySoundConnections.Add((Hotkeys)gNewHotKey, gSoundName);
                return true;
            }

            // Alten Hotkey durch neuen ersetzen
            HotkeySoundConnections.Remove((Hotkeys)tmpOld);
            HotkeySoundConnections.Add((Hotkeys)gNewHotKey, gSoundName);

            return true;

        }

        internal bool UpdateDescription(string? gDescription, string gSoundName)
        {
            if (!Sounds.ContainsKey(gSoundName))
                return false;
            
            return Sounds[gSoundName].UpdateDescription(gDescription);
        }

        internal bool UpdatePath(string gPath, string gSoundName)
        {
            

            if (!Sounds.ContainsKey(gSoundName))
                return false;

            return Sounds[gSoundName].UpdatePath(gPath);
        }


        internal Record? GetSoundByHotkey(Hotkeys gHotKey)
        {
            if (!HotkeySoundConnections.ContainsKey(gHotKey))
                return null;

            string soundName = this.HotkeySoundConnections[gHotKey];
            Sound sound = this.Sounds[soundName];
            string? description = sound.Description;
            string  path = sound.Path;
            return new Record(soundName, path, description);
        }
    }
}
