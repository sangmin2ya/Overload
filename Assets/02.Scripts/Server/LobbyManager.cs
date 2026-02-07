using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Server
{
    public class LobbyManager : MonoBehaviourPunCallbacks
    {
        [Header("방 생성하는데 쓰이는 UI")]
        [SerializeField]
        private Button joinButton;
        [SerializeField]
        private TextMeshProUGUI roomName;
        void Start()
        {
            joinButton.onClick.AddListener(CreateRoom);
        }
        /// <summary>
        /// 입력한 텍스트 기반으로 방 생성 함수
        /// </summary>
        public void CreateRoom()
        {
            if (string.IsNullOrEmpty(roomName.text))
            {
                Debug.Log("<color=red>방 이름을 입력해주세요</color>");
                return;
            }
            RoomOptions roomOptions = new RoomOptions();
            roomOptions.MaxPlayers = 4;
            roomOptions.IsVisible = true;

            PhotonNetwork.CreateRoom(roomName.text, roomOptions);
        }
        /// <summary>
        /// 방 접속 함수
        /// </summary>
        public void JoinRoom()
        {
            PhotonNetwork.JoinRoom(roomName.text);

            PhotonNetwork.LoadLevel("GameScene");
        }
        public override void OnJoinedRoom()
        {
            base.OnJoinedRoom();
            Debug.Log("<color=green>방 접속 성공</color>");

            PhotonNetwork.LoadLevel("GameScene");
        }
        /// <summary>
        /// 방 생성 성공 시 호출
        /// </summary>
        public override void OnCreatedRoom()
        {
            base.OnCreatedRoom();
            Debug.Log("<color=green>방 생성 성공</color>");
        }
        /// <summary>
        /// 방 생성 실패 시 호출
        /// </summary>
        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            base.OnCreateRoomFailed(returnCode, message);
            Debug.Log("<color=yellow>방이 이미 존재하므로 접속합니다.</color>");

            JoinRoom();
        }
    }
}