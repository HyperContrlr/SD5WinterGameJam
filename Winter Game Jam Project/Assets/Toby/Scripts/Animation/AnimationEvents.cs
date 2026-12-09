using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimationEvents : MonoBehaviour
{
    [SerializeField] public Animator animator;

    [SerializeField] public List<GameObject> ToToggle;

    [SerializeField] public List<AudioSource> sources;

    [SerializeField] public Collider bubble;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetBoolTrue(string boolName)
    {
        animator.SetBool(boolName, true);
    }
    public void SetBoolFalse(string boolName)
    {
        animator.SetBool(boolName, false);
    }

    public void PlaySound(int choice)
    {
        sources[choice].Play();
    }

    public void AcitvateObjectTrue(int choice)
    {
        ToToggle[choice].SetActive(true);
    }
    public void AcitvateObjectFalse(int choice)
    {
        ToToggle[choice].SetActive(false);
    }

    public void LoadScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void ChangeClip(AudioClip clip)
    {
        sources[0].clip = clip;
    }

    public void Bubble()
    {
        if (bubble.enabled == true)
        {
            bubble.enabled = false;
        }
        else
        {
            bubble.enabled = true;
        }
    }
}
