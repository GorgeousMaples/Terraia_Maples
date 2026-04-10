using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class CameraManager : MonoBehaviour
{
    private Transform target => GameManager.instance.player.transform;  // 玩家
    public float smoothSpeed = 5f;  // 跟随平滑度
    
    private void LateUpdate()
    {
        if (GameManager.instance.player is null) return;
        // 计算目标位置
       var targetPosition = new Vector3(
            target.position.x,
            target.position.y + 2,
            transform.position.z  // 保持相机原来的Z轴
        );
        
        // 直接跟随（无延迟）
        transform.position = targetPosition;
        
        // 平滑跟随（有延迟，更自然）
        // transform.position = Vector3.Lerp(
        //     transform.position,
        //     targetPosition,
        //     smoothSpeed * Time.deltaTime
        // );
    }
}
