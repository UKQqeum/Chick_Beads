using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private Collider2D[] Canns;// 에너미가 나올 대포들

    public IObjectPool<GameObject> Pool { get; set; }
    public float speed = 5f;

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.tag == "Cannon")
        {
            Pool.Release(this.gameObject);// 오브젝트를 풀에 반환
            gameManager.GameOver();
            Debug.Log("게임 오버");
        }
        else if (coll.gameObject.tag == "NonCannon")
        {
            Pool.Release(this.gameObject);// 오브젝트를 풀에 반환
        }
        else if (coll.gameObject.tag == this.gameObject.tag)
        {
            Pool.Release(this.gameObject);// 오브젝트를 풀에 반환
            gameManager.PreNum += 10;
            gameManager.PreBall.text = gameManager.PreNum.ToString();// 점수 더해주기
        }
    }
}
