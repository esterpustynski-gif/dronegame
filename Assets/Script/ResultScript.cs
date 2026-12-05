using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ResultScript : MonoBehaviour
{
    public bool completed;
    private TMP_Text txt;
    void Start()
    {
        txt=GetComponent<TMP_Text>();
        if(completed)
        {
            txt.text="MISSION COMPLETED"
            +"\nAll boxes delivered!"
            +"\nTotal Time: "+GameScript.finalTime.ToString("F1")+" seconds";
        }
        else
        {
            txt.text="GAME OVER"
            +"\nThe rope broke!";
        }
    }
    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }
}