using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Game.Server
{
    public class NetworkItemSpawner : Singleton<NetworkItemSpawner>
    {
        private const byte SPAWN_ITEM_EVENT = 1; // 아이템 스폰하는 이벤트 코드
        [Header("아이템 스폰 설정")]
        [Tooltip("스폰할 아이템들 리스트. 이중 랜덤 선정")]
        [SerializeField] private List<GameObject> itemPrefabs; // 스폰할 아이템들
        [Tooltip("아이템 스폰 구역 오브젝트. Position: 스폰 중심 위치, xScale: 아이템 스폰 범위")]
        [SerializeField] private Transform spawnAreaTransform; // 스폰할 위치와 범위를 지정 연결해주는 게임 오브젝트.
        [Tooltip("아이템 스폰 위치")]
        [SerializeField] private Vector2 spawnPlace = Vector2.zero; // 아이템 중심위치
        [Tooltip("아이템이 스폰되는 범위")]
        [SerializeField] private float spawnRange = 5f; // 아이템 스폰범위
        [Tooltip("한번에 스폰되는 아이템 개수")]
        [SerializeField] private int spawnCount = 5; // 아이템 스폰 개수
        [Header("아이템 자동 스폰 설정")]
        [Tooltip("아이템 자동 스폰 여부")]
        [SerializeField] private bool isAutoSpawnEnabled = false; // 아이템 자동 스폰 여부
        [Tooltip("아이템이 자동으로 스폰되는 주기")]
        [SerializeField] private float spawnTime = 5f; // 아이템 자동 스폰 주기

        void Start()
        {
            spawnAreaTransform = GameObject.Find("Spawn").transform;
            
            if (spawnAreaTransform != null)
            {
                spawnPlace = spawnAreaTransform.position + Vector3.right;
                spawnRange = spawnAreaTransform.localScale.x / 2;
            }

            if (PhotonNetwork.IsMasterClient && isAutoSpawnEnabled)
            {
                StartCoroutine(SpawnItems());
            }
        }

        private void Update()
        {
            if (PhotonNetwork.IsMasterClient && Input.GetKeyDown(KeyCode.P))
            {
                SpawnItemPile();
            }
        }

        /// <summary>
        /// 주기적으로 상품을 생성하는 코루틴
        /// </summary>
        /// <returns></returns>
        IEnumerator SpawnItems()
        {
            int count = 2; // 스폰 횟수
            int t = 0;
            while (t <= count)
            {
                t++;
                yield return new WaitForSeconds(spawnTime);

                SpawnItemPile();
            }
        }

        /// <summary>
        /// spawnCount 만큼 상품을 생성
        /// </summary>
        private void SpawnItemPile()
        {
            for (int i = 0; i < spawnCount; i++)
            {
                SpawnItem();
            }
        }

        /// <summary>
        /// 스폰 구역에 상품을 생성
        /// </summary>
        private void SpawnItem()
        {
            Vector3 randomPos = spawnPlace + new Vector2(Random.Range((int)-spawnRange, (int)spawnRange) - 0.5f, -0.5f);
            int randomItemIndex = Random.Range(0, itemPrefabs.Count);

            // 아이템이 있는 위치에는 해당하는 아이템 위에 생성
            int count = 0;
            while (count < 500)
            {
                count++;
                if (count >= 500)
                {
                    Debug.LogError("@@@@@ While문 무한루프 의심되니 확인 필요");
                    return;
                }
                Debug.Log($"아이템 생성 위치: {randomPos}\n생성 가능여부: {!StorageManager.Instance.CheckFloorProduct((Vector2Int)GridManager.Instance.WorldToCell(randomPos))}");
                if (!StorageManager.Instance.CheckFloorProduct((Vector2Int)GridManager.Instance.WorldToCell(randomPos)))
                {
                    break;
                }
                randomPos += Vector3.up;
            }

            // ? 마스터 클라이언트만 아이템을 생성
            if (PhotonNetwork.IsMasterClient)
            {
                Debug.Log($"아이템 생성: {itemPrefabs[randomItemIndex].name}");
                GameObject newItem = PhotonNetwork.Instantiate(itemPrefabs[randomItemIndex].name, randomPos, Quaternion.identity);
                ProductType productType = newItem.transform.GetChild(0).GetComponent<ProductSprite>().GetProductType();
                string jsonData = JsonConvert.SerializeObject(productType);
                // ? 이벤트를 전송하여 생성된 아이템의 PhotonView ID를 공유
                object[] eventData = { newItem.GetComponent<PhotonView>().ViewID, jsonData };
                PhotonNetwork.RaiseEvent(SPAWN_ITEM_EVENT, eventData, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendReliable);
            }
        }

        public override void OnEnable()
        {
            PhotonNetwork.NetworkingClient.EventReceived += OnEvent;
        }

        public override void OnDisable()
        {
            PhotonNetwork.NetworkingClient.EventReceived -= OnEvent;
        }

        private void OnEvent(EventData photonEvent)
        {
            if (photonEvent.Code == SPAWN_ITEM_EVENT)
            {
                object[] data = (object[])photonEvent.CustomData;
                int viewID = (int)data[0];
                string jsonData = (string)data[1];
                ProductType productType = JsonConvert.DeserializeObject<ProductType>(jsonData);

                // ? 이미 생성된 아이템을 찾음 (추가 생성 방지)
                PhotonView itemPhotonView = PhotonView.Find(viewID);
                itemPhotonView.gameObject.transform.GetChild(0).GetComponent<ProductSprite>().SetProductDesign(productType);
                if (itemPhotonView == null)
                {
                    Debug.LogWarning("해당 ViewID의 아이템을 찾을 수 없습니다. 동기화 문제 발생 가능.");
                }
            }
        }
    }
}