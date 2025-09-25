using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEditorInternal;

public class WayPointsManager : MonoBehaviour
{

    public List<Transform> wayPoints;

    //Singleton
    public static WayPointsManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
