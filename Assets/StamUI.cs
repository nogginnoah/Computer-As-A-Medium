using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.UI;

public class StamUI : MonoBehaviour
{
    public PlayerCharacterController Player;
    public Slider StamSlider;

    void Start()
    {
        if (Player == null)
            Player = FindAnyObjectByType<PlayerCharacterController>();

        StamSlider.maxValue = Player.StamCapValue;
        StamSlider.value = Player.CurrentStam;
    }

    void Update()
    {
        if (Player == null)
            return;

        StamSlider.value = Player.CurrentStam;
    }
}