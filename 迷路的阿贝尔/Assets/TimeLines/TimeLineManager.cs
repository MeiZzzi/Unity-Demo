using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class TimeLineManager : SingletonMono<TimeLineManager>
{
    private PlayableDirector playableDirector;
    public UnityAction triggerEvent;

    private void Awake()
    {
        playableDirector = GetComponent<PlayableDirector>();
    }

    public void TriggerEvent()
    {
        triggerEvent?.Invoke();
    }

    public void Play(PlayableAsset playableAsset)
    {
        playableDirector.Play(playableAsset);
    }

    public void Pause()
    {
        playableDirector.Pause();
    }

    public void Resume()
    {
        playableDirector.Resume();
    }
}