using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class selectGraffiti : MonoBehaviour
{
    public GameObject graffiti1;
    public GameObject graffiti2;
    public GameObject graffiti3;
    public void graffitiCat()
    {
        graffiti1.SetActive(true);
        graffiti2.SetActive(false);
        graffiti3.SetActive(false);
    }
    public void graffitiCloud()
    {
        graffiti2.SetActive(true);
        graffiti1.SetActive(false);
        graffiti3.SetActive(false);
    }
    public void graffitiEvil()
    {
        graffiti3.SetActive(true);
        graffiti1.SetActive(false);
        graffiti2.SetActive(false);
    }
}
