using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveData
{
    public int BallFiNum;// 저장될 최고 기록
}
public class SaveManager : MonoBehaviour
{
    private SaveData saveData = new SaveData();

    private string SAVE_DATA_DIRECTORY;// 저장할 폴더 경로
    private string SAVE_FILENAME = "/CBSaveFile.txt";// 파일 이름

    [SerializeField]
    private GameManager gameManager;// 저장될 최고 기록을 위해선 필요함

    public bool saveFile = false;// 저장의 유무 확인
    public bool loadFile = false;// 세이브 파일의 유무 확인
    private string filePath;// 저장
    // Start is called before the first frame update
    void Start()
    {
        filePath = Application.persistentDataPath + "SaveSaveData.json";// 저장 경로

        if (File.Exists(filePath))// 파일이 존재하는지 확인
        {
            LoadData();// 파일경로를 지정해 준 다음에 로드하기
        }
        else
        {
            SaveData();
        }
    }

    public void SaveData()// 데이터 저장하기
    {
        if (saveData.BallFiNum < gameManager.FiNum)
        {
            saveData.BallFiNum = gameManager.FiNum;// 기록 넣어주기
                                                   // 최종 전체 저장
            string json = JsonUtility.ToJson(saveData);// 제이슨화
            File.WriteAllText(filePath, json);
            saveFile = true;
        }
    }
    public void LoadData()// 저장된 데이터 불러오기
    {
        if (File.Exists(filePath))
        {
            
            string loadJson = File.ReadAllText(filePath);
            saveData = JsonUtility.FromJson<SaveData>(loadJson);
            gameManager.FiNum = saveData.BallFiNum;// 저장된 기록 게임에 넣어주기
            Debug.Log("로드 완료");
        }
        else
        {
            loadFile = true;
            Debug.Log("세이브 파일이 없습니다");
        }
    }
}
