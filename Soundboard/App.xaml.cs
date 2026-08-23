using System.Configuration;
using System.Data;
using System.Windows;

using Soundboard.Enumerations;
using Soundboard.Models;

namespace Soundboard
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainApplication application = new MainApplication();

            SoundCollection? collection =
                application.SoundCollectionManager.GetSoundCollection(
                    application.CurrentSoundCollection);

            if (collection == null)
                return;

            Sound sound = new Sound(@"C:\Sounds\Explosion.wav");

            bool added = collection.AddSound(
                sound,
                "Explosion",
                Hotkeys.F1);

            if (!added)
                return;

            Record? record = application.GetSoundByHotkey(Hotkeys.F1);

            if (record == null)
                return;

            MessageBox.Show(
                $"Name: {record.SongName}\n" +
                $"Path: {record.SongPath}\n" +
                $"Description: {record.SongDescription}");
        }
    }
}