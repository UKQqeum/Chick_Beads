using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using TMPro;
using DG.Tweening;
using DG.Tweening.Core;

public class TitleManager : MonoBehaviour
{
    public TextMeshProUGUI TouchText;// 천천히 깜빡일 터치 텍스트
    public LoopType loopType;
    public void LodeMain()// 게임 시작 함수
    {
        SceneManager.LoadScene("Main");
    }

    public void Exit()// 게임 종료 함수
    {
        Application.Quit();
    }
    void Start()
    {
        TouchText.DOFade(0.0f, 1).SetLoops(-1, loopType);
        if (DOTween.instance == null)// 다트윈 존재 여부 체크 - 다트윈 초기화
            DOTween.Init(false, true, logBehaviour: LogBehaviour.Default);//LogBehaviour.ErrorsOnly);

        // 다트윈 매니저 객체 가져오기
        var comp = DOTween.instance;
        if (comp != null)
        {// 돈디스트로이온로드 해제
            comp.transform.parent = null;// 혹시 부모가 있다면 해제
            SceneManager.MoveGameObjectToScene(comp.gameObject, UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)// 클릭 또는 터치 발생 시
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);// 좌표값 가져오기
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero, 0f);// 오브젝트 찾기
            if (hit.collider != null)
            {
                string click_name = hit.transform.gameObject.name;// 이름 찾기
                Debug.Log(click_name);
                if (click_name == "TouchToMain")
                    LodeMain();

            }
        }
    }
}
