using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Player))]
public class PlayerAudio : MonoBehaviour {
    //不同脚步类型的数据结构
    [System.Serializable]
    public class stepSurface {
        public string tagName;//地面tag
        public AudioClip[] moveSteps; //正常移动脚步声
        public AudioClip[] landSteps; //跳跃等落地脚步声
    }

    [Header("Step Sounds")] 
    public stepSurface[] surfaces; //脚步数据结构数组
    protected Dictionary<string,AudioClip[]> m_movesteps = new Dictionary<string, AudioClip[]>();//脚步声数组
    protected Dictionary<string,AudioClip[] >m_landsteps = new Dictionary<string, AudioClip[]>();//落地声数组
    
    [Header("Combo Attack")] 
    public AudioClip comboA;
    public AudioClip comboB;
    public AudioClip comboC;
    
    [Header("Maid Player Voice")] 
    public AudioClip player_xiu;
    [Header("Delayed time")]
    
    [SerializeField] protected float time = 0.15f;

    [Header("Sound Volume")] //调节音量
    public float stepsVolume = 0.3f;

    protected Player m_player;
    protected AudioSource m_audio;//Audio Data
    //protected float timer;//time+=Time.dt与reset

    protected void Start(){
        InitializePlayer();
        InitializeAudioData();
        InitializeStepsClips();
        InitializeCallbacks();
    }

    protected void Update(){
        HandleFootSteps();
    }

    protected virtual void InitializePlayer() => m_player = GetComponent<Player>();
    
    protected virtual void InitializeAudioData(){
        if (!TryGetComponent<AudioSource>(out m_audio)) {//避免Component不存在时在Editor中额外分配内存的情况
            m_audio = gameObject.AddComponent<AudioSource>();
        }
    }
    /// <summary>
    /// 初始化订阅事件：一次订阅一直都有效，触发时事件系统会主动调用
    /// 放在update()里反而会每帧重复订阅
    /// </summary>
    protected virtual void InitializeCallbacks(){
        //float time = m_player.particleStat.current.effectObjectData.delayedTime;
        m_player.playerEvents.OnComboA.AddListener(() =>Play(comboA,time) );
        m_player.playerEvents.OnComboB.AddListener(() =>Play(comboB,time) );
        m_player.playerEvents.OnComboC.AddListener(() =>Play(comboC) );
        m_player.playerEvents.OnJumpUp.AddListener(()=>Play(player_xiu));
        // m_player.playerEvents.OnGroundEnter.AddListener(
        //     () => PlayRandom(m_movesteps[m_player.groundTag],stepsVolume));
    }
    /// <summary>
    /// 延迟音效播放
    /// </summary>   
    protected virtual void Play(AudioClip audioClip,float delayedTime,bool stopLastAudio=true){
        if (audioClip == null) return;
        if(stopLastAudio) m_audio.Stop(); //播新音效前，先把上一个停掉
        m_audio.clip = audioClip;
        m_audio.PlayDelayed(delayedTime);//以秒
    }
    /// <summary>
    /// 即时音效播放,每次调用播放一次，连续播放会叠加
    /// </summary>
    /// <param name="audioClip"></param>
    /// <param name="stopLastAudio"></param>
    protected virtual void Play(AudioClip audioClip,bool stopLastAudio=true){
        if (audioClip == null) return;
        if(stopLastAudio) m_audio.Stop(); //播新音效前，先把上一个停掉
        m_audio.PlayOneShot(audioClip);
    }
    //可调节音量版
    protected virtual void PlayVolume(AudioClip audioClip,float volume,bool stopLastAudio=true){
        if (audioClip == null) return;
        if(stopLastAudio) m_audio.Stop(); //播新音效前，先把上一个停掉
        m_audio.PlayOneShot(audioClip,volume);
    }
    /// <summary>
    /// 随机播放几种音效中的一种，如攻击、跳跃角色的声音需要不同；可调节音量
    /// </summary>
    protected virtual void PlayRandom(AudioClip[] clips,float volume){
        if (clips != null && clips.Length > 0) {
            int index = Random.Range(0,clips.Length);
            var clip = clips[index];
            if (clip) {
                PlayVolume(clip,volume);
            }
        }
    }
    /// <summary>
    /// 初始化音效数组
    /// </summary>
    protected virtual void InitializeStepsClips(){
        foreach (var surface in surfaces) {
            m_movesteps.Add(surface.tagName, surface.moveSteps);            
            m_landsteps.Add(surface.tagName, surface.landSteps);
        }
    }
    /// <summary>
    /// 脚步声
    /// </summary>
    protected virtual void HandleFootSteps(){
        //脚底高度检测，或读取finalIk的接触状态(另外的脚本检测)
        //传消息在这里addListener，听到以后随机播放对应tag的声音
        if (m_player.isGrounded && (m_player.states.curIndex == 1 || m_player.states.curIndex == 2)) {
            PlayRandom(m_movesteps[m_player.groundTag], stepsVolume);
        }
    }
}
