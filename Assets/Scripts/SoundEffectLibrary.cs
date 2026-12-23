using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary: MonoBehaviour {

    [SerializeField] private SoundEffectGroup[] soundEffectGroups;
    private Dictionary<string, List<AudioClip>> soundDictionary;


    private void Awake() {
       InitialiseDictionary();
    }

    private void InitialiseDictionary()
    {
        soundDictionary = new Dictionary<string, List<AudioClip>>();
        foreach (SoundEffectGroup group in soundEffectGroups) {
            soundDictionary[group.name] = group.clips;
        }
    }

    public AudioClip GetRandomClip(string name) {
        if (soundDictionary.ContainsKey(name)) {
            List<AudioClip> clips = soundDictionary[name];
            if (clips.Count > 0) {
                int randomIndex = UnityEngine.Random.Range(0, clips.Count);
                return clips[randomIndex];
            } else {
                return null;
            }
        } else {
            Debug.LogWarning($"Sound effect group '{name}' not found.");
            return null;
        }
    }
}

[System.Serializable]
public struct SoundEffectGroup {
    public string name;
    public List<AudioClip> clips;
}