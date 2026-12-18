using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinStage : MonoBehaviour
{
    [SerializeField] private string[] stages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") == true)
        {
            EndStage();
        }
    }

    public void EndStage()
    {
        SceneManager.LoadScene(stages[Random.Range(0, stages.Length)]);
    }
}
