using UnityEngine;

public class ConfigsManager : PreloadableSingleton<ConfigsManager> {
    [field: SerializeField]
    public MainGameConfig MainGameConfig { get; set; }
}