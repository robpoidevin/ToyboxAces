using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCondition : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        SceneManager.LoadScene("YOU WIN!");
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("Main");
    }
}
