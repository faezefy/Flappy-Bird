using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForceWindowResolution : MonoBehaviour
{
    void Awake()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.SetResolution(650, 1000, false);
    }
}
