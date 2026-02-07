using Photon.Pun;
using UnityEngine;
using Photon.Realtime;
using ExitGames.Client.Photon;
using System.Collections;

namespace Game.Client
{
    public class NetworkItem : MonoBehaviourPunCallbacks, IPunObservable
    {
        private Rigidbody2D rb2D;
        private Collider2D itemCollider;
        private Vector2 networkPosition;
        private float networkRotation;
        private Vector2 networkVelocity;
        private float lag;

        [Header("네트워크 동기화용 이벤트 코드")]
        private float updateInterval = 0.05f; // 50ms마다 패킷 전송

        private int ownerPlayerID = -1; // 아이템을 운반하는 플레이어 ID (-1 : 마스터 클라이언트)

        private const byte POSITION_UPDATE_EVENT = 2; // 위치 동기화 이벤트 코드
        private const byte STATE_IDLE_EVENT = 3; // 방치 상태 동기화 이벤트 코드
        private const byte STATE_CARRY_EVENT = 4; // 운반 상태 동기화 이벤트 코드
        private const byte STATE_DISPLAYED_EVENT = 5; // 진열 상태 동기화 이벤트 코드

        void Awake()
        {
            rb2D = GetComponent<Rigidbody2D>();
            itemCollider = GetComponent<Collider2D>();
        }

        void Start()
        {
            if (!photonView.IsMine)
            {
                rb2D.isKinematic = true; //네트워크 소유자는 물리 연산 비활성화
            }
            else
            {
                rb2D.isKinematic = false; //마스터 클라이언트는 물리 연산 수행
                StartCoroutine(SendPositionUpdateCoroutine()); //주기적으로 패킷 전송
            }
        }

        void FixedUpdate()
        {
            if (!photonView.IsMine)
            {
                //MoveTowards를 사용하여 네트워크 데이터 반영
                rb2D.position = Vector2.MoveTowards(rb2D.position, networkPosition, Time.fixedDeltaTime * 5f);
                rb2D.rotation = Mathf.Lerp(rb2D.rotation, networkRotation, Time.fixedDeltaTime * 10f);
            }
        }

        /// <summary>
        /// Coroutine으로 주기적으로 패킷을 전송
        /// </summary>
        private IEnumerator SendPositionUpdateCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(updateInterval); //일정 시간마다 실행
                if (photonView.IsMine)
                {
                    SendPositionUpdate();
                }
            }
        }
        /// <summary>
        /// 아이템을 진열 상태로 변경
        /// </summary>
        public void SetIdleState()
        {
            object[] eventData = { photonView.ViewID };
            PhotonNetwork.RaiseEvent(STATE_IDLE_EVENT, eventData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
        }
        /// <summary>
        /// 아이템을 운반 상태로 변경
        /// </summary>
        /// <param name="playerID">운반하는 플레이어</param>
        public void SetCarryState(int playerID)
        {
            if (photonView.IsMine)
            {
                photonView.TransferOwnership(playerID);
                // Debug.Log($"[NetworkItem] {photonView.ViewID}의 소유권을 {playerID}에게 이전");
            }
            else
            {
                object[] eventData = { photonView.ViewID, playerID };
                PhotonNetwork.RaiseEvent(STATE_CARRY_EVENT, eventData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
            }
        }
        /// <summary>
        /// 아이템을 진열 상태로 변경
        /// </summary>
        public void SetDisplayedState(Vector2 position, float rotation)
        {
            object[] eventData = { photonView.ViewID, position, rotation };
            PhotonNetwork.RaiseEvent(STATE_DISPLAYED_EVENT, eventData, new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);
        }

        /// <summary>
        /// 네트워크 패킷을 전송 (오브젝트 ID 포함)
        /// </summary>
        private void SendPositionUpdate()
        {
            object[] eventData = { photonView.ViewID, rb2D.position, rb2D.rotation, rb2D.velocity };
            PhotonNetwork.RaiseEvent(POSITION_UPDATE_EVENT, eventData, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
        }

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
            if (photonEvent.CustomData is object[] == false)
            {
                return;
            }
            object[] data = (object[])photonEvent.CustomData;
            int receivedViewID = (int)data[0]; // 오브젝트 ID 확인
            if (receivedViewID != photonView.ViewID)
                return; // 자신의 오브젝트가 아니면 무시
                        //  현재 오브젝트의 PhotonView ID와 비교
            switch (photonEvent.Code)
            {
                case POSITION_UPDATE_EVENT:
                    networkPosition = (Vector2)data[1];
                    networkRotation = (float)data[2];
                    networkVelocity = (Vector2)data[3];

                    //  패킷 지연을 보정하여 튀는 문제 해결
                    //networkPosition += networkVelocity * lag;
                    break;
                case STATE_IDLE_EVENT:
                    //  아이템을 방치 상태로 변경
                    // Debug.Log("<color=red>방치 상태로 변경 수신</color>");
                    GetComponent<Product>().SetState(ProductState.방치);
                    ownerPlayerID = -1; // 아이템을 마스터가 관리하도록 변경
                    if (!photonView.IsMine && PhotonNetwork.IsMasterClient)
                    {
                        photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
                        rb2D.isKinematic = true;
                    }
                    break;
                case STATE_CARRY_EVENT:
                    //  아이템을 운반 상태로 변경
                    //Debug.Log("<color=red>운반 상태로 변경 수신</color>");
                    GetComponent<Product>().SetState(ProductState.운반);
                    int newOwnerID = (int)data[1];
                    // Debug.Log($"[NetworkItem] {receivedViewID} → {newOwnerID}가 운반 중");

                    if (photonView.Owner.ActorNumber == newOwnerID)
                    {
                        // Debug.LogWarning("[NetworkItem] 이미 소유권을 가지고 있는 플레이어에게 다시 소유권 변경 요청됨.");
                        return;
                    }
                    // 아이템을 운반하는 플레이어가 변경되었을 경우 
                    // 보내던 마스터는 패킷 전송 중지
                    if (photonView.IsMine)
                    {
                        photonView.TransferOwnership(newOwnerID);
                        StopAllCoroutines();
                        rb2D.isKinematic = true;
                        // Debug.Log($"[NetworkItem] {receivedViewID} → 소유권을 {newOwnerID}에게 넘김");
                    }
                    // 운반하는 플레이어가 자신이라면 패킷 전송 시작
                    if (PhotonNetwork.LocalPlayer.ActorNumber == newOwnerID)
                    {
                        photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
                        transform.localPosition = Vector2.zero;
                        StartCoroutine(SendPositionUpdateCoroutine());
                        rb2D.isKinematic = true;
                        // Debug.Log($"[NetworkItem] {receivedViewID} → {newOwnerID}가 패킷 전송 시작");
                    }
                    ownerPlayerID = newOwnerID;
                    break;
                case STATE_DISPLAYED_EVENT:
                    //  아이템을 진열 상태로 변경
                    // Debug.Log("<color=red>진열 상태로 변경 수신</color>");
                    GetComponent<Product>().SetState(ProductState.진열, (Vector2)data[1]);
                    ownerPlayerID = -1; // 아이템을 마스터가 관리하도록 변경
                    if (!photonView.IsMine && PhotonNetwork.IsMasterClient)
                    {
                        photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
                    }
                    // 전시된 위치 및 회전값으로 이동
                    networkPosition = (Vector2)data[1];
                    networkRotation = (float)data[2];
                    rb2D.position = (Vector2)data[1];
                    rb2D.rotation = (float)data[2];
                    rb2D.isKinematic = true;
                    break;
            }
        }

        /// <summary>
        /// 기본 네트워크 동기화 (OnPhotonSerializeView 사용)
        /// </summary>
        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(rb2D.position);
                stream.SendNext(rb2D.rotation);
                stream.SendNext(rb2D.velocity);
                stream.SendNext(PhotonNetwork.Time - info.SentServerTime); // 패킷 지연 보정
            }
            else
            {
                networkPosition = (Vector2)stream.ReceiveNext();
                networkRotation = (float)stream.ReceiveNext();
                networkVelocity = (Vector2)stream.ReceiveNext();
            }
        }
    }
}