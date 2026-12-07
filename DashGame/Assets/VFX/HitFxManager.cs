using UnityEngine;

public class HitFxManager : MonoBehaviour
{

    public static HitFxManager inst;
    [SerializeField] ParticleSystem[] hitFX1;
    [SerializeField] ParticleSystem[] pickupXpFx;
    [SerializeField] ParticleSystem[] staminaPickupXpFx;
    [SerializeField] ParticleSystem[] healthPickupXpFx;
    [SerializeField] ParticleSystem[] goldPickupXpFx;
    [SerializeField] ParticleSystem[] fireHitFx;
    [SerializeField] ParticleSystem[] dragonFireHitFx;
    [SerializeField] ParticleSystem[] acornSpitHitFx;
    [SerializeField] ParticleSystem chestSpawnFX;
    [SerializeField] ParticleSystem[] hitSprite; 

    private void Awake()
    {
        inst=this;
    }
    public void HitFX1(Vector3 pos, float scl)
    {
        for (int i = 0; i < hitFX1.Length; i++)
        {
            if (!hitFX1[i].gameObject.activeInHierarchy)
            {
                hitFX1[i].gameObject.transform.position = pos;
                hitFX1[i].gameObject.transform.localScale = Vector3.one*(scl/5); //just looked better...

                hitFX1[i].gameObject.SetActive(true);
                hitFX1[i].Play();
                return;
            }
        }
    }

    public void PickupXpFx(Vector3 pos)
    {
        for (int i = 0; i < pickupXpFx.Length; i++)
        {
            if (!pickupXpFx[i].gameObject.activeInHierarchy)
            {
                pickupXpFx[i].gameObject.transform.position = pos;
                pickupXpFx[i].gameObject.SetActive(true);
                pickupXpFx[i].Play();

                ParticleSystem childFx = null;

                foreach (Transform child in pickupXpFx[i].transform)
                {
                    childFx = child.GetComponentInChildren<ParticleSystem>();
                    if (childFx != null) break;
                }

                if (childFx != null) childFx.Play();

                return;
            }
        }
    }
    public void StaminaPickupXpFx(Vector3 pos)
    {
        for (int i = 0; i < staminaPickupXpFx.Length; i++)
        {
            if (!staminaPickupXpFx[i].gameObject.activeInHierarchy)
            {
                staminaPickupXpFx[i].gameObject.transform.position = pos;
                staminaPickupXpFx[i].gameObject.SetActive(true);
                staminaPickupXpFx[i].Play();

                ParticleSystem childFx = null;

                foreach (Transform child in staminaPickupXpFx[i].transform)
                {
                    childFx = child.GetComponentInChildren<ParticleSystem>();
                    if (childFx != null) break;
                }

                if (childFx != null) childFx.Play();

                return;
            }
        }
    }

    public void HealPickupFx(Vector3 pos)
    {
        for(int i = 0; i < healthPickupXpFx.Length - 1; i++)
        {
            if (!healthPickupXpFx[i].gameObject.activeInHierarchy)
            {
                healthPickupXpFx[i].transform.position = pos;
                healthPickupXpFx[i].gameObject.SetActive(true);
                healthPickupXpFx[i].Play();
                return;
            }
        }
    }

    public void GoldPickupFx(Vector3 pos)
    {
        for (int i = 0; i < goldPickupXpFx.Length - 1; i++)
        {
            if (!goldPickupXpFx[i].gameObject.activeInHierarchy)
            {
                goldPickupXpFx[i].transform.position = pos;
                goldPickupXpFx[i].gameObject.SetActive(true);
                goldPickupXpFx[i].Play();
                return;
            }
        }
    }

    public void FireHitFx(Vector3 pos, Quaternion rot)
    {
        for(int i = 0; i < fireHitFx.Length; i++)
        {
            if (!fireHitFx[i].gameObject.activeInHierarchy)
            {
                fireHitFx[i].gameObject.transform.position = pos;
                fireHitFx[i].gameObject.transform.rotation = rot;
                fireHitFx[i].gameObject.SetActive(true);
                fireHitFx[i].Play();

                ParticleSystem childFx = null;

                foreach (Transform child in fireHitFx[i].transform)
                {
                    childFx = child.GetComponentInChildren<ParticleSystem>();
                    if (childFx != null) break;
                }

                if (childFx != null) childFx.Play();

                return;
            }
        }
    }

    public void DragonFireHit(Vector3 pos, Quaternion rot)
    {
        for (int i = 0; i < dragonFireHitFx.Length; i++)
        {
            if (!dragonFireHitFx[i].isPlaying)
            {
                dragonFireHitFx[i].gameObject.transform.position=pos;
                //dragonFireHitFx[i].gameObject.transform.rotation = rot;
                dragonFireHitFx[i].Play();
                return;
            }
        }
    }
    public void AcornSpitHit(Vector3 pos, Quaternion rot)
    {
        for (int i = 0; i < acornSpitHitFx.Length; i++)
        {
            if (!acornSpitHitFx[i].isPlaying)
            {
                acornSpitHitFx[i].gameObject.transform.position = pos;
                acornSpitHitFx[i].Play();
                return;
            }
        }
    }

    public void HitSprite(Vector3 pos)
    {
        for(int i = 0; i < hitSprite.Length; i++)
        {
            if (!hitSprite[i].isPlaying)
            {
                hitSprite[i].gameObject.transform.position = pos;
                hitSprite[i].Play();
                return;
            }
        }   
    }

    public void SpawnChestFX(Vector3 position, Quaternion rotation)
    {
        chestSpawnFX.transform.position = position;
        chestSpawnFX.transform.rotation = rotation;
        chestSpawnFX.Play();
    }
}
