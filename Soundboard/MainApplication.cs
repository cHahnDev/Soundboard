using Soundboard.Enumerations;
using Soundboard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace Soundboard
{
    internal class MainApplication
    {
        internal SoundCollectionManager SoundCollectionManager {  get; private set; }
        internal string CurrentSoundCollection { get; private set; }

        internal MainApplication() 
        {
            SoundCollectionManager = new SoundCollectionManager();
            CurrentSoundCollection = "default";
            SoundCollectionManager.AddSoundCollection(CurrentSoundCollection);
        }

        internal Record? GetSoundByHotkey(Hotkeys gHotKey)
        {
            if (!SoundCollectionManager.ContainsCollection(CurrentSoundCollection))
                return null;
            // Frage 1: Hist die NullRückgabe durch die If oben nicht ausgeschlossen?
            SoundCollection currrentCollection = SoundCollectionManager.GetSoundCollection(CurrentSoundCollection)!;
            return currrentCollection.GetSoundByHotkey(gHotKey);
        }

    }
}
