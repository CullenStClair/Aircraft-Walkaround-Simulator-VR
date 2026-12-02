using System;
using UnityEngine;
using UnityEngine.Serialization;

public enum TrainingPresetId
{
    Guided,
    Independent
}

[Serializable]
public sealed class TrainingSettings
{
    public bool highlightingEnabled;
    [FormerlySerializedAs("flashlightEnabled")]
    public bool flashlightFeatureEnabled;
    public bool nightModeEnabled;

    public TrainingSettings()
    {
    }

    public TrainingSettings(bool highlightingEnabled, bool flashlightFeatureEnabled, bool nightModeEnabled)
    {
        this.highlightingEnabled = highlightingEnabled;
        this.flashlightFeatureEnabled = flashlightFeatureEnabled;
        this.nightModeEnabled = nightModeEnabled;
    }

    public TrainingSettings Clone()
    {
        return new TrainingSettings(highlightingEnabled, flashlightFeatureEnabled, nightModeEnabled);
    }
}

[CreateAssetMenu(menuName = "Aircraft Walkaround/Training Preset")]
public sealed class TrainingPresetDefinition : ScriptableObject
{
    [SerializeField] private TrainingPresetId presetId;
    [SerializeField] private string displayName;
    [SerializeField, TextArea(2, 4)] private string description;
    [SerializeField] private TrainingSettings settings = new();

    public TrainingPresetId PresetId => presetId;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? presetId.ToString() : displayName;
    public string Description => description;
    public TrainingSettings Settings => settings ??= new TrainingSettings();

    public static TrainingPresetDefinition CreateRuntime(
        TrainingPresetId presetId,
        string displayName,
        string description,
        TrainingSettings settings)
    {
        TrainingPresetDefinition preset = CreateInstance<TrainingPresetDefinition>();
        preset.presetId = presetId;
        preset.displayName = displayName;
        preset.description = description;
        preset.settings = settings;
        preset.name = $"{displayName} (Runtime)";
        return preset;
    }
}
