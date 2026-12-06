using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    public static string SavePath => Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
    public static int LoadedSaveVersion { get; private set; }

    public const int SAVE_VERSION = 1;
    public const string SAVE_FILE_NAME = "SaveData.json";

    public static void Save()
    {
        SaveData saveData = new();

        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }
    }

    public static void Load()
    {
        if (!File.Exists(SavePath))
            return;

        // Read JSON string.
        string json = string.Empty;

        try
        {
            json = File.ReadAllText(SavePath);
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }

        if (string.IsNullOrEmpty(json))
            return;

        // Convert JSON from string to SaveData.
        SaveData loadedData = null;

        try
        {
            loadedData = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }

        if (loadedData == null || OptionsManager.Instance == null)
            return;

        // Set the variables on load.
        LoadedSaveVersion = loadedData.saveVersion;

        if (LoadedSaveVersion < 1)
            return;

        PlayerScript.timeMinutesRecord = loadedData.recordMinutes;
        PlayerScript.timeSecondsRecord = loadedData.recordSeconds;

        OptionsManager.Instance.SetMasterVolume(loadedData.masterVolume);
        OptionsManager.Instance.SetSFXVolume(loadedData.sfxVolume);
        OptionsManager.Instance.SetMusicVolume(loadedData.musicVolume);

        OptionsManager.Instance.SetLanguage(loadedData.languageCode);

        OptionsManager.Instance.PostProcessWeight = loadedData.postProcessWeight;
        OptionsManager.Instance.PostProcessBloom = loadedData.postProcessBloom;
        OptionsManager.Instance.PostProcessAmbientOcclusion = loadedData.postProcessAmbientOcclusion;
        OptionsManager.Instance.PostProcessMotionBlur = loadedData.postProcessMotionBlur;
        OptionsManager.Instance.PostProcessColorGrading = loadedData.postProcessColorGrading;
        OptionsManager.Instance.PostProcessChromaticAberration = loadedData.postProcessChromaticAberration;
    }

    public static void Delete()
    {
        if (!File.Exists(SavePath))
            return;

        File.Delete(SavePath);
    }
}
