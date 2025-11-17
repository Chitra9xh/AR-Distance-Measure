/*
 This script first calculates the distance and displays above the line.
I built is like so, that we can drag and drop the items needed (Point prefab, Line Prefab, and the Distance Text) on to the script in the inspector tab. 
I personally find it difficut and annoying to match the names in both the code and unity editor, so I use this method. 

First tap sets the starting point, second tap sets the end point and then the third tap resets the dots. ALl this happens after vufoira tracks ground plane. 
 */


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;
using UnityEngine.UI;
using TMPro;

public class ARDistanceMeasure : MonoBehaviour
{
    [Header("References")]
    public GameObject pointPrefab;
    public Text distanceText;
    public LineRenderer linePrefab;

    private List<GameObject> points = new List<GameObject>();
    private LineRenderer line;
    private PlaneFinderBehaviour planeFinderBehaviour;

    void Start()
    {
        planeFinderBehaviour = GetComponent<PlaneFinderBehaviour>();
        planeFinderBehaviour.OnInteractiveHitTest.AddListener(OnHitTest);
    }

    private void OnHitTest(HitTestResult result)
    {
        GameObject newPoint = Instantiate(pointPrefab, result.Position, result.Rotation);
        points.Add(newPoint);

        if (points.Count == 2)
        {
            if (line == null)
            {
                line = Instantiate(linePrefab);
                line.positionCount = 2;
                line.startWidth = 0.005f;
                line.endWidth = 0.005f;
            }

            line.SetPosition(0, points[0].transform.position);
            line.SetPosition(1, points[1].transform.position);

            float distance = Vector3.Distance(points[0].transform.position, points[1].transform.position);
            distanceText.text = "Distance: " + distance.ToString("F2") + " m";
        }
        else if (points.Count > 2)
        {
            foreach (var p in points)
                Destroy(p);

            points.Clear();

            if (line != null)
            {
                Destroy(line.gameObject);
                line = null;
            }

            distanceText.text = "";
            Debug.Log("Reset complete — ready for next measurement.");
        }
    }
}
