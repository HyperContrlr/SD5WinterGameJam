using UnityEngine;
using UnityEngine.UI;

public class UnscaledTimeShader : MonoBehaviour
{
    private Material mat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mat = GetComponent<Image>().material;
    }

    // Update is called once per frame
    void Update()
    {
        mat.SetFloat("_Unscaled_Time", Time.unscaledTime);
    }
}
