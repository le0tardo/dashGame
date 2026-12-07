using UnityEngine;

[CreateAssetMenu(fileName = "SessionData", menuName = "Scriptable Objects/Session Data")]
public class SessionData : ScriptableObject
{
    public HeroStatsObject hero; //for when there are multiple

    public int level;
    public int gold;

    public float health;
    public float stamina;
    public float impactDamage;
    public float weaponDamage;
    public float defence;
    public float maxSpeed;
    public float glide;
    public float bounce;

    public HeroEquipmentObject helmet;
    public HeroEquipmentObject mainHand;
    public HeroEquipmentObject offHand;
    public HeroEquipmentObject buckle;

    public PetObject pet;
    /*
    public HeroRelicObject relic1;
    public HeroRelicObject relic2;
    public HeroRelicObject relic3;
    */

    public float remainingBossHealth;

}
