using UnityEngine;
using Fungus;

/// <summary>
/// Custom Fungus Command: Show Level Map
///
/// Muncul di Fungus flowchart under kategori "UI".
/// Menampilkan map panel dengan level buttons, dan mengatur
/// level mana yang locked/unlocked/completed.
///
/// Di Fungus flowchart:
/// 1. Add Command → UI → Show Level Map
/// 2. Set "Unlock Up To Level" ke level yang mau di-unlock
///    Contoh: 2 → level 1 completed, level 2 bisa diklik, level 3+ locked
/// 3. Atau set manual per level lewat levelStates array
/// </summary>
[CommandInfo("UI", "Show Level Map", "Tampilkan map dengan level lock/unlock")]
[AddComponentMenu("")]
public class ShowLevelMap : Command
{
    public enum SetMode
    {
        UnlockUpTo,
        Manual
    }

    [Tooltip("Cara set level states")]
    [SerializeField] protected SetMode mode = SetMode.UnlockUpTo;

    [Tooltip("(UnlockUpTo) Level berapa yang di-unlock. Level sebelumnya = completed, sesudahnya = locked.")]
    [SerializeField] protected IntegerData unlockUpToLevel = new IntegerData(1);

    [Tooltip("(Manual) Set state per level. 0=locked, 1=unlocked, 2=completed")]
    [SerializeField] protected int[] levelStates;

    [Tooltip("Tunggu sampai player memilih level sebelum lanjut flowchart?")]
    [SerializeField] protected bool waitForSelection = true;

    public override void OnEnter()
    {
        LevelMapManager map = LevelMapManager.Instance;

        if (map == null)
        {
            Debug.LogError("ShowLevelMap: LevelMapManager tidak ditemukan di scene!");
            Continue();
            return;
        }

        // Set level states
        if (mode == SetMode.UnlockUpTo)
        {
            map.UnlockUpToLevel(unlockUpToLevel.Value);
        }
        else
        {
            if (levelStates != null && levelStates.Length > 0)
            {
                map.SetAllLevelStates(levelStates);
            }
        }

        // Show the map
        map.ShowMap();

        if (waitForSelection)
        {
            // Tunggu player pilih level, baru lanjut flowchart
            map.onLevelSelected = (selectedLevel) =>
            {
                map.onLevelSelected = null;
                Continue();
            };
        }
        else
        {
            Continue();
        }
    }

    public override string GetSummary()
    {
        if (mode == SetMode.UnlockUpTo)
            return "Unlock up to level " + unlockUpToLevel.Value;
        else
            return "Manual level states";
    }

    public override Color GetButtonColor()
    {
        return new Color32(230, 200, 100, 255);
    }
}
