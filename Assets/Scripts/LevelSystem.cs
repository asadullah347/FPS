using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSystem : MonoBehaviour
{
    public int level;
    public float currentXp;
    public float requiredXp;

    private float lerpTimer;
    private float ldelayTimer;
    [Header("UI")]
    public Image frontXpBar;
    public Image backXpBar;
    [Header("Multipliers")]
    [Range(1f,300f)]
    public float additionMultiplier = 300;
    [Range(2f, 4f)]
    public float powerMultiplier = 2;
    [Range(7f, 14f)]
    public float divisonMultiplier = 7;
    // Start is called before the first frame update
    void Start()
    {
        frontXpBar.fillAmount = currentXp / requiredXp;
        backXpBar.fillAmount = currentXp / requiredXp;
        requiredXp = CalculateRequiredXp();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateXPUI();
        if(currentXp > requiredXp)
            LevelUp();

    }
    public void UpdateXPUI()
    {
        float xpFreaction = currentXp / requiredXp;
        float FXP = frontXpBar.fillAmount;
        if(FXP < xpFreaction)
        {
            ldelayTimer = Time.deltaTime;
            backXpBar.fillAmount = xpFreaction;
            if(ldelayTimer > 3)
            {
                lerpTimer += Time.deltaTime;
                float percentComplete = lerpTimer / 4;
                frontXpBar.fillAmount = Mathf.Lerp(FXP,backXpBar.fillAmount, percentComplete);
            }
        }
    }
    public void GainExperienceFlateRate(float xpGained)
    {
        currentXp += xpGained;
        lerpTimer = 0f;
    }
    public void LevelUp()
    {
        level++;
        frontXpBar.fillAmount = 0f;
        backXpBar.fillAmount = 0f;
        currentXp = Mathf.RoundToInt(currentXp - requiredXp);
        GetComponent<PlayerHealth>().IncreaseHealth(level);
        requiredXp = CalculateRequiredXp();
    }

    private int CalculateRequiredXp()
    {
        int solvedForRequiredXp = 0;
        for(int levelCycle =1; levelCycle <= level; levelCycle++)
        {
            solvedForRequiredXp += (int)Mathf.Floor(levelCycle + additionMultiplier * Mathf.Pow(powerMultiplier, levelCycle / divisonMultiplier));
        }
        return solvedForRequiredXp / 4;
    }
}
