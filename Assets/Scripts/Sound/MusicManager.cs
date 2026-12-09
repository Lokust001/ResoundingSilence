/*
* Author: Brenden
* Contributors:
* Last Modified: 11/30/2026
* Summary: Manages the music
*/
using System.Threading.Tasks;
using FMOD.Studio;
using UnityEngine;

public class MusicManager : BaseManager
{
    public static MusicManager Instance;

    private EventInstance BGM;

    protected virtual void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public async override Awaitable InitManager()
    {
        await base.InitManager();

        BGM = AudioManager.Instance.CreateEventInstance(FMODEvents.Instance.BGM);



        //the following if-else block could be changed to a Switch statement -Josh
        StopAll();


        await setupPublicEvents();
    }

    public override async Awaitable DeconstructManager()
    {
        await base.DeconstructManager();

        StopAll();

        await Task.CompletedTask;
    }

    public async Awaitable setupPublicEvents()
    {
        GenericPublicEvents.StartGamePressed += startMusic;

        await Task.CompletedTask;
    }

    private void OnDestroy()
    {
        StopAll();
        GenericPublicEvents.StartGamePressed -= startMusic;
    }

    public void startMusic()
    {
        BGM.setParameterByName("musicstate", 1);
        BGM.start();
        BGM.setVolume(.4f);
    }



    void StopAll()
    {
        //levelBGM.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        BGM.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
}
