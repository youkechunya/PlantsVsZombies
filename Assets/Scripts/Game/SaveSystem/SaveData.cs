using System.Collections.Generic;

public class SaveData
{
    public bool[] advantureCompleted;
    public bool[] miniGameCompleted;
    public bool[] challengeCompleted;
    public bool[] campaignCompleted;

    public bool[] unlockPlant;
    public bool[] encounteredZombie;

    public float bgmVolume = 1.0f;
    public float sfxVolume = 1.0f;
    public TimeState timeState = TimeState.Normal;

    public int difficult = 1;

    public int unlockAdvantageLevel = 1;
    public bool unLockWheelBarrow;

    public List<int> lastSelectedCards;

    public bool fullScreen;
    public bool autoCollect;
    public bool naturalGenerateCrate;

    public int[] survivalHighestFlags;
}
