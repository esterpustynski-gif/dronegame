using UnityEngine;
using UnityEngine.SceneManagement;

public class GameScript : MonoBehaviour
{
    public RopeScript rope;
    public DeliveryScript delivery;
    public static float finalTime;
    public float timer=0f;
    private bool ended=false;
    void Update()
    {
        if(ended)
        {
            return;
        }
        timer+=Time.deltaTime;
        if(rope.broken)
        {
            ended=true;
            Invoke("GameOver",3f);
        }
        else if(delivery.delivered>=delivery.total)
        {
            ended=true;
            finalTime=timer;
            SceneManager.LoadScene("MissionComplete");
        }
    }

    void GameOver()
    {
        SceneManager.LoadScene("LossScreen");
    }
}