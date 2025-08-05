using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CMF;

namespace TCGMusicMod
{
    [BepInPlugin("com.kori144.tcgmusicmod", "TCG Music Mod", "1.0.1")]
    public class TCGMusicMod : BaseUnityPlugin
    {
        private static List<string> mp3Files;
        private static AudioSource customSource;
        private static GameObject audioObject;
        private static Dictionary<string, AudioClip> loadedClips = new Dictionary<string, AudioClip>();
        private static bool musicInitialized = false;
        public static bool isPlaying = false;
        private static string musicFolder;

        void Awake()
        {
            Logger.LogInfo("TCGMusicMod: Initializing...");

            var harmony = new Harmony("com.kori144.tcgmusicmod");
            harmony.PatchAll();

            musicFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "TCGMusic");
            Directory.CreateDirectory(musicFolder);
            
            Logger.LogInfo($"TCGMusicMod: Music folder path: {musicFolder}");
        }

        void Update()
        {
            // Debug: Log current scene name
            string currentScene = SceneManager.GetActiveScene().name;
            
            // Initialize music when in Title scene, similar to BepInExPlugin
            if (currentScene == "Title" && !musicInitialized)
            {
                Logger.LogInfo("TCGMusicMod: Initializing music in Title scene");
                StartCoroutine(InitializeMusic());
                musicInitialized = true;
            }
            
            // Reset when returning to title
            if (currentScene == "Title" && isPlaying)
            {
                Logger.LogInfo("TCGMusicMod: Stopping music - returned to Title");
                StopCustomMusic();
            }
            
            // Start playing when in Start scene OR main menu scene
            if ((currentScene == "Start" || currentScene == "MainMenu" || currentScene == "Menu") && !isPlaying && loadedClips.Count > 0)
            {
                Logger.LogInfo($"TCGMusicMod: Starting music in {currentScene} scene with {loadedClips.Count} clips");
                Logger.LogInfo($"TCGMusicMod: About to set isPlaying = true and start coroutine");
                isPlaying = true;
                StartCoroutine(PlayRandomMusicLoop());
            }
            else if ((currentScene == "Start" || currentScene == "MainMenu" || currentScene == "Menu") && !isPlaying && loadedClips.Count == 0)
            {
                Logger.LogWarning($"TCGMusicMod: In {currentScene} scene but no clips loaded");
            }
            
            // Log scene name every few seconds for debugging
            if (Time.frameCount % 300 == 0) // Every 5 seconds at 60fps
            {
                Logger.LogInfo($"TCGMusicMod: Current scene: {currentScene}, isPlaying: {isPlaying}, loadedClips: {loadedClips.Count}");
            }
        }

        private IEnumerator InitializeMusic()
        {
            mp3Files = Directory.GetFiles(musicFolder, "*.mp3").Union(
                      Directory.GetFiles(musicFolder, "*.wav")).Union(
                      Directory.GetFiles(musicFolder, "*.ogg")).ToList();

            if (audioObject == null)
            {
                audioObject = new GameObject("CustomMusicPlayer");
                customSource = audioObject.AddComponent<AudioSource>();
                customSource.loop = false;
                customSource.volume = 1.0f; // Start with full volume
                customSource.spatialBlend = 0f; // 2D audio (not 3D positioned)
                customSource.playOnAwake = false;
                customSource.priority = 64; // Medium priority
                DontDestroyOnLoad(audioObject);
                
                Logger.LogInfo($"TCGMusicMod: Created AudioSource with volume: {customSource.volume}, spatialBlend: {customSource.spatialBlend}");
            }

            if (mp3Files.Count > 0)
            {
                Logger.LogInfo($"TCGMusicMod: Found {mp3Files.Count} music file(s). Loading...");
                
                foreach (string file in mp3Files)
                {
                    yield return StartCoroutine(LoadAudioClip(file));
                }
                
                Logger.LogInfo($"TCGMusicMod: Loaded {loadedClips.Count} audio clips.");
            }
            else
            {
                Logger.LogInfo("TCGMusicMod: No music files found. Please add .mp3, .wav, or .ogg files to the TCGMusic folder.");
            }
        }

        private IEnumerator LoadAudioClip(string clipPath)
        {
            AudioType audioType = AudioType.UNKNOWN;
            string extension = Path.GetExtension(clipPath).ToLower();
            
            switch (extension)
            {
                case ".mp3":
                    audioType = AudioType.MPEG;
                    break;
                case ".wav":
                    audioType = AudioType.WAV;
                    break;
                case ".ogg":
                    audioType = AudioType.OGGVORBIS;
                    break;
            }

            Logger.LogInfo($"TCGMusicMod: Loading audio file: {clipPath} as {audioType}");

            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip("file://" + clipPath, audioType))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Logger.LogError($"TCGMusicMod: Error loading {clipPath}: {www.error}");
                }
                else
                {
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                    if (clip != null)
                    {
                        string name = Path.GetFileNameWithoutExtension(clipPath);
                        clip.name = name;
                        loadedClips[name] = clip;
                        Logger.LogInfo($"TCGMusicMod: Successfully loaded clip: {name} (Length: {clip.length}s)");
                    }
                    else
                    {
                        Logger.LogError($"TCGMusicMod: Failed to get AudioClip from {clipPath}");
                    }
                }
            }
        }

        private void StopCustomMusic()
        {
            Logger.LogInfo($"TCGMusicMod: StopCustomMusic called - was playing: {isPlaying}");
            if (customSource != null && customSource.isPlaying)
            {
                customSource.Stop();
                Logger.LogInfo("TCGMusicMod: Stopped audio source");
            }
            isPlaying = false;
            Logger.LogInfo("TCGMusicMod: Set isPlaying to false");
        }

        private IEnumerator PlayRandomMusicLoop()
        {
            Logger.LogInfo("TCGMusicMod: PlayRandomMusicLoop started");
            Logger.LogInfo($"TCGMusicMod: Initial state - Scene: {SceneManager.GetActiveScene().name}, isPlaying: {isPlaying}");
            
            while ((SceneManager.GetActiveScene().name == "Start" || 
                    SceneManager.GetActiveScene().name == "MainMenu" || 
                    SceneManager.GetActiveScene().name == "Menu") && isPlaying)
            {
                Logger.LogInfo($"TCGMusicMod: In while loop - Scene: {SceneManager.GetActiveScene().name}, isPlaying: {isPlaying}");
                
                if (loadedClips.Count == 0)
                {
                    Logger.LogWarning("TCGMusicMod: No clips loaded, waiting...");
                    yield return new WaitForSeconds(5f);
                    continue;
                }

                string randomClipName = loadedClips.Keys.ElementAt(Random.Range(0, loadedClips.Count));
                AudioClip clip = loadedClips[randomClipName];
                
                Logger.LogInfo($"TCGMusicMod: Selected clip: {randomClipName} in scene {SceneManager.GetActiveScene().name}");

                if (clip != null && customSource != null)
                {
                    Logger.LogInfo($"TCGMusicMod: Clip and source are not null, proceeding with playback");
                    
                    // Try to use the same audio settings as the game's music
                    if (CSingleton<SoundManager>.Instance != null)
                    {
                        var soundManager = CSingleton<SoundManager>.Instance;
                        if (soundManager.m_MusicSrc01 != null)
                        {
                            // Copy audio settings from the game's music source
                            customSource.outputAudioMixerGroup = soundManager.m_MusicSrc01.outputAudioMixerGroup;
                            Logger.LogInfo("TCGMusicMod: Using game's audio mixer group");
                        }
                        else
                        {
                            Logger.LogWarning("TCGMusicMod: SoundManager.m_MusicSrc01 is null");
                        }
                        
                        // Sync volume with game's music volume
                        customSource.volume = SoundManager.MusicVolume;
                        Logger.LogInfo($"TCGMusicMod: Set volume to game's music volume: {SoundManager.MusicVolume}");
                    }
                    else
                    {
                        Logger.LogWarning("TCGMusicMod: SoundManager instance is null");
                        customSource.volume = 0.7f; // Fallback volume
                    }
                    customSource.clip = clip;
                    
                    Logger.LogInfo($"TCGMusicMod: About to play - Volume: {customSource.volume}, Clip length: {clip.length}s, Clip loaded: {clip.loadState}");
                    customSource.Play();
                    
                    // Wait a frame to check if it's actually playing
                    yield return null;
                    Logger.LogInfo($"TCGMusicMod: After Play() - AudioSource.isPlaying: {customSource.isPlaying}, AudioSource.time: {customSource.time}");

                    if (!customSource.isPlaying)
                    {
                        Logger.LogError("TCGMusicMod: AudioSource failed to start playing! Trying again...");
                        yield return new WaitForSeconds(1f);
                        continue;
                    }

                    // Wait until clip finishes playing or scene changes
                    Logger.LogInfo("TCGMusicMod: Starting playback wait loop");
                    int waitCounter = 0;
                    while (customSource.isPlaying && 
                           (SceneManager.GetActiveScene().name == "Start" || 
                            SceneManager.GetActiveScene().name == "MainMenu" || 
                            SceneManager.GetActiveScene().name == "Menu") && isPlaying)
                    {
                        waitCounter++;
                        
                        // Update volume in real-time to match game's music volume
                        if (CSingleton<SoundManager>.Instance != null)
                        {
                            customSource.volume = SoundManager.MusicVolume;
                        }
                        
                        if (waitCounter % 300 == 0) // Log every 5 seconds
                        {
                            Logger.LogInfo($"TCGMusicMod: Still playing - Time: {customSource.time:F1}s / {clip.length:F1}s, Volume: {customSource.volume}");
                        }
                        yield return null;
                    }
                    
                    Logger.LogInfo($"TCGMusicMod: Playback wait loop ended - isPlaying: {customSource.isPlaying}, scene: {SceneManager.GetActiveScene().name}");

                    customSource.Stop();
                    
                    // Small pause between tracks
                    yield return new WaitForSeconds(1f);
                }
                else
                {
                    Logger.LogError($"TCGMusicMod: Clip or audio source is null - clip: {clip != null}, customSource: {customSource != null}");
                    yield return new WaitForSeconds(5f);
                }
            }
            
            isPlaying = false;
            Logger.LogInfo($"TCGMusicMod: PlayRandomMusicLoop ended - Final scene: {SceneManager.GetActiveScene().name}, Final isPlaying: {isPlaying}");
        }
    }

    // Harmony patch to mute original game music similar to BepInExPlugin approach
    [HarmonyPatch(typeof(SoundManager), "Update")]
    public static class SoundManagerPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SoundManager __instance)
        {
            // Mute the original music sources when our custom music is playing
            string currentScene = SceneManager.GetActiveScene().name;
            if ((currentScene == "Start" || currentScene == "MainMenu" || currentScene == "Menu") && TCGMusicMod.isPlaying)
            {
                if (__instance.m_MusicSrc01 != null)
                {
                    if (__instance.m_MusicSrc01.isPlaying && __instance.m_MusicSrc01.volume > 0f)
                    {
                        UnityEngine.Debug.Log("TCGMusicMod: Muting original music source 1");
                    }
                    __instance.m_MusicSrc01.volume = 0f;
                }
                if (__instance.m_MusicSrc02 != null)
                {
                    if (__instance.m_MusicSrc02.isPlaying && __instance.m_MusicSrc02.volume > 0f)
                    {
                        UnityEngine.Debug.Log("TCGMusicMod: Muting original music source 2");
                    }
                    __instance.m_MusicSrc02.volume = 0f;
                }
            }
        }
    }
}
