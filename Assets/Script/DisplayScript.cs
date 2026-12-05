using UnityEngine;
using TMPro;

public class DisplayScript : MonoBehaviour
{
    public RopeScript rope;
    private TMP_Text txt;
    public DeliveryScript delivery;
    public GameScript game;
    void Start()
    {
        txt=GetComponent<TMP_Text>();
    }
    void Update()
    {
        txt.text="Maximum Force: "+rope.maxF.ToString("F0")+" N"+"\nCurrent Force: "+rope.currentF.ToString("F0")+" N"+"\nDelivered: "+delivery.delivered+"/"+delivery.total+"\nTime: "+game.timer.ToString("F1")+"s";
        if(rope.currentF>rope.maxF*0.8f || rope.broken)
        {
            txt.color=Color.red;
        }
        else
        {
            txt.color=Color.white;
        }
    }
}
