using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Gameover : MonoBehaviour
{

    // Time in seconds to delay (five seconds for example):
    public float delayTime = 5f;


    private void Start()
    {
            Invoke("DelayedAction", delayTime);
    }

    void DelayedAction()
    {
        SceneManager.LoadScene("EndScene");
    }

}