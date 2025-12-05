using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine.UIElements;
using DG.Tweening.Core.Easing;

public class GameManager : MonoBehaviour
{
    public GameObject BackP;// 일시정지 판넬

    public int PreNum = 0;// 현재까지 맞춘 공 횟수
    public int FiNum;// 이전까지 최대로 맞춘 공 횟수

    public TextMeshProUGUI PreBall;// 현재까지 맞춘 공
    public TextMeshProUGUI PreESCBall;// ESC의 현재까지 맞춘 공 ? 이거 위에랑 같은걸 써도 될듯한 느낌
    public TextMeshProUGUI FiBall;// 최다수로 맞춘 공

    public Transform spawnPoint;// 나타날 위치 - 대포
    public GameObject CannonBall;// 발사될 공

    [SerializeField]
    private Enemy enemy;

    [SerializeField]
    private SaveManager saveManager;

    public float currLTime = 0f;// 시간 담당 변수
    public float EneTime = 3f;// 공이 날아올 시간

    public bool BallBool = false;
    public GameObject[] Buttons;// 재시작과 돌아가기 구분을 위해

    public void Exit()// 게임 종료 함수
    {
        saveManager.SaveData();// 데이터 저장하기
        Application.Quit();
    }
    void Start()
    {
        Time.timeScale = 1;
        BackP.SetActive(false);
        Buttons[0].SetActive(false);// 화면으로 돌아가기
        Buttons[1].SetActive(false);// 재시작
        PreESCBall.text = "현재 기록: " + PreNum.ToString();
        FiBall.text = "최대 기록: " + FiNum.ToString();
    }
    void Update()
    {
        if (Time.timeScale == 1)
        {
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 &&
            Input.GetTouch(0).phase == TouchPhase.Began))
            {
                Debug.Log("클릭");
                Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);// 좌표값 가져오기
                RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero, 0f);// 오브젝트 찾기
                if (hit.collider != null)
                {
                    string click_name = hit.transform.gameObject.name;// 이름 찾기
                    Shoot(click_name);
                    Debug.Log(click_name);
                }
            }
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameStop();
        }// 일시정지
        currLTime += Time.deltaTime;// 시간이 흐르게 해 줌

        while (currLTime >= EneTime)// 2초마다 생성할 것
        {
            RenderAtt();
            Debug.Log("시간: " + currLTime);
            Debug.Log("맞춘 공 횟수" + PreNum);

            if (EneTime > 0.5)
            {
                EneTime -= 0.1f;
            }
            else
                EneTime = 1f;
            currLTime -= EneTime;
        }
    }
    public void GameStop()// 일시정지
    {
        Time.timeScale = 0;
        BackP.SetActive(true);// 백 판넬 활성화하기
        Buttons[0].SetActive(true);
        Buttons[1].SetActive(false);
        PreESCBall.text = "현재 기록: " + PreNum.ToString();
        return;
    }
    public void Stop_Start()// 일시정지 취소
    {
        Time.timeScale = 1;
        Buttons[0].SetActive(false);
        BackP.SetActive(false);// 백 판넬 비활성화
        return;
    }
    public void GameOver()// 게임 오버 시 나올 함수
    {
        Time.timeScale = 0;
        BackP.SetActive(true);
        Buttons[0].SetActive(false);
        Buttons[1].SetActive(true);
        PreESCBall.text = "현재 기록: " + PreNum.ToString();
        if (PreNum > FiNum)// 현재 기록이 전의 최대 기록보다 많을 때
        {
            FiNum = PreNum;// 최대 기록에 현재 기록 넣기
            FiBall.text = "최대 기록: " + FiNum.ToString();
        }
        else
            FiBall.text = "최대 기록: " + FiNum.ToString();
        saveManager.SaveData();// 데이터 저장하기
    }
    public void Game_ReStart()// 게임 오버 후 재시작하기
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Shoot(string CoName)// 어느 영역을 터치했는지
    {
        if (BallBool == false)
        {
            BallBool = true;
            switch (CoName)
            {
                case "RB":// 오른쪽 아래
                    AttSoo(0, 500f, 0f, Vector3.right, 2.9f, -3.55f);
                    break;
                case "LB":// 왼쪽 아래
                    AttSoo(180, 500f, 0f, Vector3.left, -2.9f, -3.55f);
                    break;
                case "RT":// 오른쪽 위
                    AttSoo(0, 500f, 450f, Vector3.right, 2.9f, -1.5f);//2, 1.96
                    break;
                case "LT":// 왼쪽 위
                    AttSoo(180, 500f, 450f, Vector3.left, -2.9f, -1.5f);
                    break;
                default:
                    break;
            }
        }
    }
    void AttSoo(int a, float b, float c, Vector3 d, float rl, float rlu)// 플레이어가 쏠 공이 나타날지 정하는 함수
    {
        //GameObject newBullet = Instantiate(CannonBall, spawnPoint.position,
        //    Quaternion.identity) as GameObject;
        if (BallBool == true)
        {
            var enemyGo = ObjectPoolManager.Instance.Pool.Get();
            enemyGo.SetActive(true);
            //enemyGo.transform.position = this.spawnPoint.position;
            enemyGo.transform.position = new Vector3(rl, rlu, 0);
            enemyGo.transform.rotation = Quaternion.Euler(0, a, 0);
            enemyGo.GetComponent<Rigidbody2D>().AddForce(d * b + Vector3.up * c);
            Debug.Log(enemyGo.transform.position + "탄환 위치");
            //GameObject newBullet = Instantiate(CannonBall);
            Debug.Log("생성됨!!!!!!");
            //newBullet.transform.position = new Vector3(rl, rlu, 0);
            //newBullet.transform.rotation = Quaternion.Euler(0, a, 0);
            //newBullet.GetComponent<Rigidbody2D>().AddForce(d * b + Vector3.up * c);
            BallBool = false;
        }
    }
    public void RenderAtt()// 어느 대포에서 발사할지 랜덤하게 정하는 함수
    {
        int Ran = Random.RandomRange(0, 4);// 0부터 3까지
        //ThisBall = Instantiate(ThisBall);
        //Instantiate(ThisBall);
        switch (Ran)
        {
            case 0:
                Debug.Log("왼쪽 아래 대포");
                LR(-10f, -3.5f, 180, Vector3.right, 0f);
                break;
            case 1:
                Debug.Log("오른쪽 아래 대포");
                LR(10f, -3.5f, 0, Vector3.left, 0f);
                break;
            case 2:
                Debug.Log("왼쪽 위 대포");
                LR(-10f, 3.0f, 180, Vector3.right, 160f);
                break;
            case 3:
                Debug.Log("오른쪽 위 대포");
                LR(10f, 3.0f, 0, Vector3.left, 160f);
                break;
            default:
                Debug.Log("대포 없음");
                break;
        }
    }
    void LR(float a, float b, int c, Vector3 d, float e)// 공이 어디서 어느 방향으로 날아갈지 정하는 함수
    {
        var enemyGo = ObjectPoolManager.Instance.Pool.Get();
        enemyGo.SetActive(true);
        enemyGo.transform.position = new Vector3(a, b, 0);
        enemyGo.transform.rotation = Quaternion.Euler(0, c, 0);

        enemyGo.GetComponent<Rigidbody2D>().AddForce(d * 300f + Vector3.down * e);
        Debug.Log(enemyGo.transform.position + "날아오는 위치");
        //GameObject bbb = Instantiate(ball);
        //bbb.transform.position = new Vector3(a, b, 0);// 이 위치에 공이 생성됨
        //bbb.transform.rotation = Quaternion.Euler(0, c, 0);
        //bbb.GetComponent<Rigidbody2D>().AddForce(d * 300f + Vector3.down * e);// 대포를 향해 날아감
    }
}
