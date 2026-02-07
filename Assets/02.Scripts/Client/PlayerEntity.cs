using Game.Client;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class PlayerEntity : MonoBehaviourPunCallbacks
{
    private CursorController cursorController; // 게임 매니져 작업 전 임시로 선언

    private Product heldProduct = null;
    [Header("피벗 위치")]
    [Tooltip("플레이어가 든 상품 위치 피봇")]
    [SerializeField] private Transform holdingPivot;
    [Tooltip("커서 이동 범위 중심 피봇")]
    [SerializeField] private Transform cursorPivot;
    [Header("미니맵용")]
    [SerializeField] private GameObject minimapMe;//미니맵에 표시될 본인 오브젝트
    public Transform CursorPivot
    {
        get
        {
            return cursorPivot;
        }
    }

    public bool isHoldingItem => heldProduct != null;

    private void Start()
    {
        if (photonView.IsMine)
        {
            cursorController = FindObjectOfType<CursorController>();
            cursorController.SetPlayer(this);
            minimapMe.SetActive(true);
        }
    }

    public void HoldProduct(Product getProduct)
    {
        switch (getProduct.CurrentState)
        {
            case ProductState.방치:
                StorageManager.Instance.RemoveFloorProduct(getProduct.CellPosition);
                break;
            case ProductState.운반:
                break;
            case ProductState.진열:
                StorageManager.Instance.RemoveShownProduct(getProduct.CellPosition);
                break;
        }

        if (isHoldingItem)
        {
            DropProduct();
            return;
        }

        getProduct.SetState(ProductState.운반);
        getProduct.transform.SetParent(holdingPivot);
        getProduct.transform.localPosition = Vector3.zero;
        getProduct.GetComponent<NetworkItem>().SetCarryState(PhotonNetwork.LocalPlayer.ActorNumber);

        heldProduct = getProduct;

        StorageManager.Instance.AddHangProduct(heldProduct);
    }

    public void DropProduct()
    {
        if (!isHoldingItem)
        {
            // Debug.Log($"There is No Holding Product");
            return;
        }

        heldProduct.SetPhysicTypeDynamic(true);
        heldProduct.transform.position = cursorController.transform.position;
        heldProduct.transform.SetParent(null);
        heldProduct = null;
    }

    public void ShowProduct()
    {
        if (!isHoldingItem)
        {
            // Debug.Log($"There is No Holding Product");
            return;
        }
        heldProduct.transform.SetParent(null);
        heldProduct.SetState(ProductState.진열);
        StorageManager.Instance.AddShownProduct(heldProduct, heldProduct.CellPosition);

        heldProduct.GetComponent<NetworkItem>().SetDisplayedState(heldProduct.transform.position, 0);
        heldProduct = null;
    }
}
