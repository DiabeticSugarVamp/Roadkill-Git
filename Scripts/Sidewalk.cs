using System.Collections.Generic;
using UnityEngine;

public class Sidewalk : MonoBehaviour
{
    [SerializeField] private Transform treePreFab;

    public HashSet<int> Init(float z)
    {
        transform.position = new Vector3(0, 0, z);

        HashSet<int> locations = new() { -6, 6 };

        //population of obstacles
        int numTrees = Random.Range(1, 5);

        for (int i = 0; i < numTrees; i++)
        {
            Transform tree = Instantiate(treePreFab, transform);

            int xPos = Random.Range(-5, 6);
            tree.position = new Vector3(xPos, 0.2f, z);
            locations.Add(xPos);
        }
        return locations;
    }
}
