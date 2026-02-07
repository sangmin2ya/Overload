using System;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CursorController : MonoBehaviour
{
    private PlayerEntity playerEntity; // 일단 플레이어를 임시로 받아오기는 하는데 이게 본인이 맞는지 어떻게 판단하는가?
    private Transform playerPivot;
    [SerializeField] private float cursorDistance = 1f;

    private void Start()
    {
        //PlayerEntity[] players = FindObjectsOfType<PlayerEntity>();
        //for (int i = 0; i < players.Length; i++)
        //{
        //    if (players[i].GetComponent<PhotonView>().IsMine)
        //    {
        //        player = players[i];
        //        break;
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        if (playerEntity == null)
            return;
        
        if (Input.GetMouseButtonDown(0))
        {
            Product getProduct = CheckRaycastProduct();
            if (getProduct == null)
            {
                playerEntity.DropProduct();
            }
            else
            {
                playerEntity.HoldProduct(getProduct);
            }
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            if (playerEntity.isHoldingItem)
            {
                playerEntity.ShowProduct();
            }
        }

        DrawCursor();
    }

    public void SetPlayer(PlayerEntity spawnedPlayer)
    {
        playerEntity = spawnedPlayer;
        playerPivot = playerEntity.CursorPivot;
    }

    private void DrawCursor()
    {
        Vector2 camPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos = new Vector2(
            Mathf.Round(Mathf.Clamp(camPos.x, playerPivot.position.x - cursorDistance, playerPivot.position.x + cursorDistance) + .5f) - .5f, 
            Mathf.Round(Mathf.Clamp(camPos.y, playerPivot.position.y - cursorDistance, playerPivot.position.y + cursorDistance) + .5f) - .5f
            );
        
        transform.position = mousePos;
    }

    private Product CheckRaycastProduct()
    {
        Vector2 _mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        int layerMask = 1 << LayerMask.NameToLayer("Product");
        RaycastHit2D hit = Physics2D.Raycast(_mousePos, Vector2.zero, 10, layerMask);
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out Product product))
            {
                return product;
            }
        }
        return null;
    }

    /// <summary>
    /// 커서 position의 타일맵 좌표를 불러온다
    /// </summary>
    /// <returns></returns>
    public Vector3Int GetCursorCell()
    {
        return GridManager.Instance.WorldToCell(
            Camera.main.ScreenToWorldPoint(Input.mousePosition));
    }

    public void SetCursorData()
    {
        
    }
}

public enum CursorMode
{
    
}