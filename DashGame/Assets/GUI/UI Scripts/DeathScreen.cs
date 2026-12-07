using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] GameObject otherScreen;
    [SerializeField] BossDoorBehaviour bossDoorBehaviour;

    private void OnEnable()
    {
        if(otherScreen!=null)otherScreen.SetActive(false);
    }

    public void ExitFromDeathScreen()
    {
        Application.Quit();
    }
    public void RestartLevelFromDeathScreen()
    {
        LevelManager.inst.ResetLevel();
    }

    public void GoToLobby()
    {
        LevelManager.inst.sessionData.gold += Mathf.RoundToInt(LevelManager.inst.gold);

        if (bossDoorBehaviour != null)
        {
            LevelManager.inst.sessionData.remainingBossHealth = bossDoorBehaviour.currentHealth;
        }

        LevelManager.inst.ResetTime();

        SceneManager.LoadSceneAsync(0);
    }
}
