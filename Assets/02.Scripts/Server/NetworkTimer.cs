using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

namespace Game.Server
{
    public class NetworkTimer : MonoBehaviourPunCallbacks
    {
        private const string TimerKey = "Timer"; // 룸 프로퍼티 키
        private float _startTime;
        private float _duration;
        private bool _isTimerRunning = false;
        [SerializeField]
        private TextMeshProUGUI timerText;
        [SerializeField]
        private TMP_InputField timerInput;
        [SerializeField]
        private Button timerButton;

        void Start()
        {
            timerText.text = "00:00";
            timerButton.onClick.AddListener(() =>
            {
                if (float.TryParse(timerInput.text, out float time))
                {
                    SetTimer(time);
                }
                else
                {
                    Debug.LogWarning("올바른 시간을 입력하세요.");
                }
            });
            if (!PhotonNetwork.IsMasterClient)
            {
                timerInput.gameObject.SetActive(false);
                timerButton.gameObject.SetActive(false);
            }
        }

        void Update()
        {
            if (_isTimerRunning)
            {
                float elapsedTime = (float)PhotonNetwork.Time - _startTime;
                float remainingTime = Mathf.Max(_duration - elapsedTime, 0);

                timerText.text = $"{Mathf.FloorToInt(remainingTime / 60)}:{Mathf.FloorToInt(remainingTime % 60):00}";

                if (remainingTime <= 0)
                {
                    _isTimerRunning = false;
                    timerText.text = "<color=red>시간 종료!</color>";
                    timerText.transform.DOShakeRotation(1.0f, 10.0f, 90, 90);
                }
            }
        }

        /// <summary>
        /// 방장이 설정한 시간을 모든 클라이언트에게 동기화
        /// </summary>
        public void SetTimer(float time)
        {
            if (!PhotonNetwork.IsMasterClient)
            {
                return; // 방장만 설정 가능
            }

            Hashtable props = new Hashtable
            {
                { TimerKey, (float)PhotonNetwork.Time + time } // 현재 네트워크 시간 기준
            };

            PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        }

        /// <summary>
        /// 룸 프로퍼티 변경 감지
        /// </summary>
        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            if (propertiesThatChanged.ContainsKey(TimerKey))
            {
                _startTime = (float)PhotonNetwork.Time;
                _duration = (float)propertiesThatChanged[TimerKey] - _startTime;
                _isTimerRunning = true;
            }
        }
    }
}