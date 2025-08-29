using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnModel : MonoBehaviour
{
    public GameObject modelPrefab;
    public Transform trans;

    public void directlySpawnModel()
    {
    Instantiate(modelPrefab, trans.position, trans.rotation);
   }
}
