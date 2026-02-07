using UnityEngine;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;

namespace Game.Client
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField]
        private Transform playerSpawnPlace;
        [SerializeField]
        private float playerSpawnRange = 5f;
        public GameObject player;
        void Start()
        {
            Invoke("SpawnPlayer", 1f);
            playerSpawnPlace = GameObject.Find("Store").transform;
        }
        public void SpawnPlayer()
        {
            Vector2 randomPos = playerSpawnPlace.position + new Vector3(Random.Range(-playerSpawnRange, playerSpawnRange), 0);
            player = PhotonNetwork.Instantiate("Player", randomPos, Quaternion.identity);
        }
    }
}