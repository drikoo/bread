using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridSingleton : MonoBehaviour
{
    public static Grid Instance { get; private set; }

    private void Awake()
    {
        // 检查是否已经存在实例
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 保证全局只有一个实例
            return;
        }

        Instance = this.GetComponent<Grid>();
    }

}
