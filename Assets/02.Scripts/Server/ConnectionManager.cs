using System.Collections;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Server
{
    public class ConnectionManager : MonoBehaviourPunCallbacks
    {
        [SerializeField]
        private TextMeshProUGUI text;
        [SerializeField]
        private TMP_InputField nickNameInput;
        [SerializeField]
        private Button GoLobbyButton;
        /// <summary>
        /// 서버 접속 시도
        /// </summary>
        void Start()
        {
            nickNameInput.gameObject.SetActive(false);

            PhotonNetwork.ConnectUsingSettings();
            SetText("서버 접속 중");

            GoLobbyButton.onClick.AddListener(JoinLobby);
        }
        /// <summary>
        /// 서버 접속 성공 시 호출
        /// </summary>
        public override void OnConnected()
        {
            base.OnConnected();
            print("<color=yellow>서버 접속 성공</color>");

            SetText("마스터 서버 접속 중");
        }
        /// <summary>
        /// 마스터 서버 접속 성공 시 호출
        /// </summary>
        public override void OnConnectedToMaster()
        {
            base.OnConnectedToMaster();
            print("<color=yellow>마스터 서버 접속 성공</color>");

            PhotonNetwork.JoinLobby();

            SetText("로비 접속 중");
        }
        /// <summary>
        /// 로비 진입 성공시 호출되는 함수
        /// </summary>
        public override void OnJoinedLobby()
        {
            base.OnJoinedLobby();
            print("<color=green>로비 접속 성공</color>");

            nickNameInput.gameObject.SetActive(true);
            StopAllCoroutines();
            text.text = "아이디를 입력해주세요";
        }
        public void JoinLobby()
        {
            PhotonNetwork.NickName = nickNameInput.text;
            // 씬 이동
            PhotonNetwork.LoadLevel("ServerTestScene");
        }
        /// <summary>
        /// 출력되는 텍스트 변경용 함수
        /// </summary>
        private void SetText(string str)
        {
            StopAllCoroutines();
            StartCoroutine(PrintText(str));
        }
        private IEnumerator PrintText(string str)
        {
            text.text = str;
            while (true)
            {
                text.text += ".";
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
}