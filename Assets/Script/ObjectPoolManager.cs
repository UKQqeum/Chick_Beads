using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance;

    public int defaultCapacity = 10;
    public int maxPoolSize = 15;
    public GameObject EnemyPrefab;
    public Canvas mainCanvas;

    public IObjectPool<GameObject> Pool { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this.gameObject);
        Init();
    }
    private void Init()
    {// 오브젝트 생성, 풀에서 오브젝트 가져오는 함수, 오브젝트 비활성화 호출 함수, 파괴 함수, 중복 반환 체크
        // 처음 미리 생성하는 오브젝트 개수, 저장할 오브젝트의 최대 개수
        Pool = new ObjectPool<GameObject>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool,
            OnDestroyPoolObject, true, defaultCapacity, maxPoolSize);
        //for (int i = 0; i < defaultCapacity; i++)// 미리 오브젝트 생성 해놓기
        //{
        //    Enemy enemy = CreatePooledItem().GetComponent<Enemy>();
        //    enemy.Pool.Release(enemy.gameObject);
        //}
    }
    private GameObject CreatePooledItem()// 생성
    {
        GameObject poolGo = Instantiate(EnemyPrefab);
        poolGo.GetComponent<Enemy>().Pool = this.Pool;
        return poolGo;
    }
    private void OnTakeFromPool(GameObject poolGo)// 사용
    {
        poolGo.SetActive(true);
    }
    private void OnReturnedToPool(GameObject poolGo)// 반환
    {
        poolGo.SetActive(false);
    }
    private void OnDestroyPoolObject(GameObject poolGo)// 삭제
    {
        Destroy(poolGo);
    }
}
