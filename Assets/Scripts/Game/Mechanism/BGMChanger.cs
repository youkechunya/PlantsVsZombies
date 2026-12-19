using UnityEngine;

public class BGMChanger : LevelMechanism
{
    [SerializeField] private BGMType bgmType;

    protected override void MechanismEvent()
    {
        AudioManager.Instance.bgmPlayer.PlayMusic(bgmType);
    }
}
