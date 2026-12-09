using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtons : MonoBehaviour
{
    [SerializeField] private Animator settings;
    [SerializeField] private Animator credits;

    public void LoadScene(Animator animator)
    {
        animator.SetBool("Transition", true);

    }
    public void LoadSceneWithNoTransition(string scene)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }
    public void Quit()
    {

        Application.Quit();
    }
    public void PlaySound(AudioSource audioSource)
    {
        audioSource.Play();
    }
    public void TriggerAnimationTrue(string boolName)
    {
        settings.SetBool(boolName, true);
    }

    public void TriggerAnimationFalse(string boolName)
    {
        settings.SetBool(boolName, false);
    }

    public void TriggerCreditsTrue(string boolName)
    {
        credits.SetBool(boolName, true);
    }

    public void TriggerCreditsFalse(string boolName)
    {
        credits.SetBool(boolName, false);
    }
}
