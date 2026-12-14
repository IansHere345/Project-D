using System.Data.SqlTypes;
using UnityEngine;

public class levelVarientManager : MonoBehaviour
{
    public GameObject platform1;
    public GameObject platform2;
    public GameObject platform3;
    public GameObject platform4;
    public GameObject platform5;
    public GameObject platform6;
    public GameObject platform7;
    public GameObject lavaBlock1;
    public GameObject lavaBlock2;
    public GameObject lavaBlock3;
    public GameObject lavaBlock4;
    public GameObject lavaBlock5;
    public GameObject lavaBlock6;
    public GameObject lavaBlock7;
    public GameObject lavaBlock8;
    public GameObject lavaBlock9;
    public GameObject lavaBlock10;
    public GameObject lavaBlock11;
    public GameObject lavaBlock12;
    public GameObject movingLavaBlock1;
    public GameObject movingLavaBlock2;
    public GameObject movingLavaBlock3;
    public GameObject movingLavaBlock4;
    public GameObject movingLavaBlock5;
    public GameObject movingLavaBlock6;
    public GameObject movingLavaBlock7;
    public GameObject lavaSphere1;
    public GameObject jumppad;

    void Start()
    {
        int variation = GameManager.Instance.score; //The variation is determined by the score

        if (variation == 1)
        {
            platform1.SetActive(true);
            platform2.SetActive(true);
            platform3.SetActive(true);
            platform4.SetActive(true);
            platform5.SetActive(true);
            platform6.SetActive(true);
            platform7.SetActive(true);
            lavaBlock1.SetActive(false);
            lavaBlock2.SetActive(false);
            lavaBlock3.SetActive(false);
            lavaBlock4.SetActive(false);
            lavaBlock5.SetActive(false);
            lavaBlock6.SetActive(false);
            lavaBlock7.SetActive(false);
            lavaBlock8.SetActive(false);
            lavaBlock9.SetActive(false);
            lavaBlock10.SetActive(false);
            lavaBlock11.SetActive(false);
            lavaBlock12.SetActive(false);
            movingLavaBlock1.SetActive(false);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(false);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 2)
        {
            platform1.SetActive(true);
            platform2.SetActive(true);
            platform3.SetActive(true);
            platform4.SetActive(true);
            platform5.SetActive(true);
            platform6.SetActive(true);
            platform7.SetActive(true);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(false);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(false);
            lavaBlock5.SetActive(false);
            lavaBlock6.SetActive(false);
            lavaBlock7.SetActive(false);
            lavaBlock8.SetActive(false);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(false);
            lavaBlock12.SetActive(false);
            movingLavaBlock1.SetActive(false);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(false);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 3)
        {
            platform1.SetActive(false);
            platform2.SetActive(true);
            platform3.SetActive(true);
            platform4.SetActive(true);
            platform5.SetActive(true);
            platform6.SetActive(true);
            platform7.SetActive(true);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(false);
            lavaBlock5.SetActive(false);
            lavaBlock6.SetActive(false);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(false);
            lavaBlock12.SetActive(false);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(false);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 4)
        {
            platform1.SetActive(false);
            platform2.SetActive(true);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(true);
            platform7.SetActive(true);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(false);
            lavaBlock5.SetActive(false);
            lavaBlock6.SetActive(false);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(false);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 5)
        {
            platform1.SetActive(false);
            platform2.SetActive(false);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(false);
            platform7.SetActive(false);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(true);
            lavaBlock5.SetActive(true);
            lavaBlock6.SetActive(false);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(false);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 6 || variation == 7)
        {
            platform1.SetActive(false);
            platform2.SetActive(false);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(false);
            platform7.SetActive(false);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(true);
            lavaBlock5.SetActive(true);
            lavaBlock6.SetActive(true);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(false);
            movingLavaBlock3.SetActive(true);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(false);
            jumppad.SetActive(true);
        }
        if (variation == 8 || variation == 9)
        {
            platform1.SetActive(false);
            platform2.SetActive(false);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(false);
            platform7.SetActive(false);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(true);
            lavaBlock5.SetActive(true);
            lavaBlock6.SetActive(true);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(true);
            movingLavaBlock3.SetActive(true);
            movingLavaBlock4.SetActive(false);
            movingLavaBlock5.SetActive(false);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(true);
            jumppad.SetActive(false);
        }
        if (variation == 10 || variation == 11)
        {
            platform1.SetActive(false);
            platform2.SetActive(false);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(false);
            platform7.SetActive(false);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(true);
            lavaBlock5.SetActive(true);
            lavaBlock6.SetActive(true);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(true);
            movingLavaBlock3.SetActive(true);
            movingLavaBlock4.SetActive(true);
            movingLavaBlock5.SetActive(true);
            movingLavaBlock6.SetActive(false);
            movingLavaBlock7.SetActive(false);
            lavaSphere1.SetActive(true);
            jumppad.SetActive(false);
        }
        if (variation >= 12)
        {
            platform1.SetActive(false);
            platform2.SetActive(false);
            platform3.SetActive(false);
            platform4.SetActive(false);
            platform5.SetActive(false);
            platform6.SetActive(false);
            platform7.SetActive(false);
            lavaBlock1.SetActive(true);
            lavaBlock2.SetActive(true);
            lavaBlock3.SetActive(true);
            lavaBlock4.SetActive(true);
            lavaBlock5.SetActive(true);
            lavaBlock6.SetActive(true);
            lavaBlock7.SetActive(true);
            lavaBlock8.SetActive(true);
            lavaBlock9.SetActive(true);
            lavaBlock10.SetActive(true);
            lavaBlock11.SetActive(true);
            lavaBlock12.SetActive(true);
            movingLavaBlock1.SetActive(true);
            movingLavaBlock2.SetActive(true);
            movingLavaBlock3.SetActive(true);
            movingLavaBlock4.SetActive(true);
            movingLavaBlock5.SetActive(true);
            movingLavaBlock6.SetActive(true);
            movingLavaBlock7.SetActive(true);
            lavaSphere1.SetActive(true);
            jumppad.SetActive(false);
        }
    }
}
