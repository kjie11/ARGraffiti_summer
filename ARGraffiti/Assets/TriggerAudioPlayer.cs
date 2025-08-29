using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerAudioPlayer : MonoBehaviour
{
    public AudioSource audioSource; // 拖入音效 AudioSource
    public Transform rayOrigin;

    void Update()
    {
        // 按下右手扳机
        if (OVRInput.GetDown(OVRInput.RawButton.RIndexTrigger))
        {
            // if (!audioSource.isPlaying)
            // {
            //     audioSource.Play();
            // }
            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // 检查是否碰到 WhiteBoard
            if (hit.transform.CompareTag("WhiteBoard"))
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
        }
        }

        // 松开右手扳机
        if (OVRInput.GetUp(OVRInput.RawButton.RIndexTrigger))
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause(); // 或 .Stop() 立即停止播放
            }
        }
    }
}