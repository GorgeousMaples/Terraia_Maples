using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : Singleton<MusicManager>
{
    // 音源
    private AudioSource source;
    
    // 标题音乐
    [SerializeField] private AudioClip titleMusic;
    // 主世界音乐
    [SerializeField] private AudioClip mainMusic;
    
    protected override void OnAwake()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayTitleMusic()
    {
        source.clip = titleMusic;
        source.Play();
    }
    
    public void PlayMainMusic()
    {
        source.clip = mainMusic;
        source.Play();
    }
}
