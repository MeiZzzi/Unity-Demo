using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraManager : SingletonMono<CameraManager>
{
    private CinemachineVirtualCamera currentCamera;
    private void Awake()
    {
        currentCamera = GameObject.Find("PlayerFllowCamera").GetComponent<CinemachineVirtualCamera>();
    }

    public void SwapCamera(CinemachineVirtualCamera swappedCamera)
    {
        if (currentCamera != null) currentCamera.enabled = false;
        swappedCamera.enabled = true;
        currentCamera = swappedCamera;
    }
}