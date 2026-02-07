using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using Random = UnityEngine.Random;
using Newtonsoft.Json;
using TMPro;

public class NetworkSubmissionGenerator : Singleton<NetworkSubmissionGenerator>
{
    [Header("제출 기록 UI")]
    [SerializeField]
    private TextMeshProUGUI submissionCountText;
    private int _submissionCount = 0;
    /*
public class WarehouseItem
{
    public Enum Color { get; set; }
    public Enum Image { get; set; }
    public Enum Alphabet { get; set; }
}
*/
    private const byte SUBMISSION_UPDATE_EVENT = 6; // 주문목록 동기화 이벤트
    private const byte SUBMISSION_COUNT_EVENT = 7; // 주문 갯수 동기화 이벤트

    //private List<ProductType> currentProductTypes; // 현재 창고 내용물
    private List<List<ProductType>> existingSubmissions = new List<List<ProductType>>(); // 기존 제출 목록들

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O) && PhotonNetwork.IsMasterClient)
        {
            EnsureSubmissionCount();
        }
    }

    public List<List<ProductType>> GetExistingSubmissions()
    {
        return existingSubmissions;
    }

    public void RemoveSubmission(List<ProductType> submission)
    {
        existingSubmissions.Remove(submission);
        _submissionCount++;
        SetSubmissionCount();
        // 제출 목록이 제거된 후 자동으로 새로운 목록 생성
        EnsureSubmissionCount();
    }
    /// <summary>
    /// 제출 갯수 표시
    /// </summary>
    private void ShowSubmissionCount(int count)
    {
        submissionCountText.text = $"{count}";
    }

    // 제출 목록이 2개가 되도록 보장
    private void EnsureSubmissionCount()
    {
        while (existingSubmissions.Count < 2)
        {
            List<ProductType> newSubmission = GenerateSubmissionList();
            if (newSubmission.Count == 0) break; // 더 이상 생성할 수 없는 경우

            existingSubmissions.Add(newSubmission);

            int i = 1;
            foreach (var type in newSubmission)
            {
                Debug.Log($"<color=yellow>재료{i++} - 과일: {type.FruitType}, 색: {type.BackgroundColor}, 알파벳: {type.AlphaType}</color>");
            }
        }
        SetSubmissionList(existingSubmissions);
    }

    public List<ProductType> GenerateSubmissionList()
    {
        List<ProductType> submissionList = new List<ProductType>();

        // 제출 목록 길이를 랜덤으로 결정
        int submissionLength = Random.Range(1, 5);

        // 임시 창고 내용물 리스트 생성
        List<ProductType> tempProductTypes = new List<ProductType>(StorageManager.Instance.CurrentProductType);

        // 기존 제출 목록의 아이템들 제거
        foreach (var submission in existingSubmissions)
        {
            foreach (var item in submission)
            {
                for (int i = 0; i < tempProductTypes.Count; i++)
                {
                    if (tempProductTypes[i].IsCorrect(item))
                    {
                        tempProductTypes.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // 조건을 만족할 때 까지 제출 목록 생성
        while (tempProductTypes.Count > 0 && submissionList.Count < submissionLength)
        {
            // 랜덤 아이템 선택
            int randomIndex = Random.Range(0, tempProductTypes.Count);
            ProductType selectedItem = tempProductTypes[randomIndex];
            submissionList.Add(selectedItem);

            // 선택된 아이템과 같은 특성을 가진 아이템들 제거
            tempProductTypes.RemoveAll(item =>
                item.BackgroundColor == selectedItem.BackgroundColor ||
                //item.FruitColor == selectedItem.FruitColor ||
                item.AlphaType == selectedItem.AlphaType ||
                item.FruitType == selectedItem.FruitType
            );
        }

        return submissionList;
    }
    /// <summary>
    /// 네트워크로 제출 목록 동기화 이벤트 전송
    /// </summary>
    public void SetSubmissionList(List<List<ProductType>> submissionList)
    {
        //기본적으로 리스트를 지원하지 않으므르 Json으로 변환하여 전송
        string jsonData = JsonConvert.SerializeObject(submissionList);

        PhotonNetwork.RaiseEvent(SUBMISSION_UPDATE_EVENT, jsonData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
    }

    public void SetSubmissionCount()
    {
        PhotonNetwork.RaiseEvent(SUBMISSION_COUNT_EVENT, _submissionCount, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
    }

    // 제출 목록 생성 메서드
    public void GenerateAllSubmissions()
    {
        existingSubmissions = new List<List<ProductType>>();
        EnsureSubmissionCount(); // 초기에 2개의 제출 목록 생성
    }

    // 창고 아이템 초기화 메서드
    public void InitializeWarehouse()
    {
        //currentProductTypes = new List<ProductType>(items);
        existingSubmissions = new List<List<ProductType>>();
        // EnsureSubmissionCount();
    }

    /*
    // 현재 제출 목록들 가져오기
    public List<List<ProductType>> GetCurrentSubmissions()
    {
        return new List<List<ProductType>>(existingSubmissions);
    }
    */
    public override void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += OnEventReceived;
    }

    public override void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= OnEventReceived;
    }

    private void OnEventReceived(EventData photonEvent)
    {
        if (photonEvent.Code == SUBMISSION_UPDATE_EVENT)
        {
            string jsonData = (string)photonEvent.CustomData;
            existingSubmissions = JsonConvert.DeserializeObject<List<List<ProductType>>>(jsonData);

            // 제출 목록 갱신 - UI 업데이트
            SubmissionUIManager.Instance.UpdateSubmissionUI(existingSubmissions);
        }
        else if (photonEvent.Code == SUBMISSION_COUNT_EVENT)
        {
            _submissionCount = (int)photonEvent.CustomData;
            ShowSubmissionCount(_submissionCount);
        }
    }
}