using UnityEngine;
using System.Collections;
using System.Collections.Generic;
[System.Serializable]
public class GameData
{
    public Vector3 playerPosition;
    public bool intro;
    public List<int> currentAmmos;
    public int location;
    public int deathsFound;
    public int repressedEmotionsFreed;
    public bool spinalDeathActive, hippoDeathActive, thalaDeathActive, amgydDeathActive, finalDeathActive, continueButtonActive;
    public GameData()
    {
        this.playerPosition = new Vector3(-36.77f, -14.46f, 8.39000034f);
        this.intro = true;
        this.currentAmmos = new List<int> {6};
        this.location = 0;
        
        this.spinalDeathActive = false;
        this.hippoDeathActive = false;
        this.thalaDeathActive = false;
        this.amgydDeathActive = false;
        this.finalDeathActive = false;

        this.continueButtonActive = false;
        this.deathsFound = 0;
        this.repressedEmotionsFreed = 0;
    }
}
