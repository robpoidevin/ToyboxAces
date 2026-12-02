using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public int score;
    RingScore check;

    // Update is called once per frame
    void Update()
    {
        if (score == 21)
        {
            SceneManager.LoadScene("YOU WIN!");
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        Debug.Log(collider.gameObject.name);
        if (collider.gameObject.tag == "Ring")
        {
            check = collider.gameObject.GetComponent<RingScore>();
            if (check.triggered)
            {
                score++;
            }
        }
        
    }
}
