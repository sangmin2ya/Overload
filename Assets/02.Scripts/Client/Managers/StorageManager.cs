using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorageManager : Singleton<StorageManager>
{
    private SerializableDictionary<Vector2Int, Product> floorProductData = new SerializableDictionary<Vector2Int, Product>();   // 바닥에 둔 상품
    private SerializableDictionary<Vector2Int, Product> shownProductData = new SerializableDictionary<Vector2Int, Product>();   // 벽에 걸린 상품
    private List<Product> hangProductData = new List<Product>();                                                                // 손에 들고있는 상품
    private List<ProductType> currentProductType = new List<ProductType>();                                                     // 현재 창고에 존재하는 아이템의 수
    public List<ProductType> CurrentProductType
    {
        get
        {
            return currentProductType;
        }
    }
    /// <summary>
    /// 현재 창고에 해당하는 재고가 존재하는가?
    /// </summary>
    /// <returns></returns>
    public bool GetHasProduct(Product product)
    {
        return false;
    }

    /// <summary>
    /// 재고 생성 시 창고 데이터에 내용 추가
    /// </summary>
    /// <param name="product"></param>
    public void IncreaseProductCount(ProductType product)
    {
        currentProductType.Add(product);
    }

    #region 재고 확인
    public bool CheckFloorProduct(Vector2Int productPosition)
    {
        return floorProductData.ContainsKey(productPosition);
    }

    public bool CheckShoenProduct(Vector2Int productPosition)
    {
        return shownProductData.ContainsKey(productPosition);
    }
    #endregion

    public Product GetFloorProduct(Vector2Int productPosition)
    {
        floorProductData.TryGetValue(productPosition, out Product returnProduct);
        return returnProduct;
    }

    #region 재고 저장 데이터 추가
    /// <summary>
    /// 바닥에 둔 상품 데이터 추가 메서드,
    /// Dict 형태로 상품의 위치를 Key 값으로 하여 저장.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="productPosition"></param>
    public void AddFloorProduct(Product item, Vector2Int productPosition)
    {
        if (!floorProductData.TryAdd(productPosition, item))
        {
            // Debug.Log($"@@@@@@@@ Fail to add Floor Product Data: '{item.name}', '{productPosition}'");
        }
    }

    /// <summary>
    /// 진열된 상품 데이터 추가 메서드
    /// Dict 형태로 상품의 위치를 Key 값으로 하여 저장.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="productPosition"></param>
    public void AddShownProduct(Product item, Vector2Int productPosition)
    {
        if (!shownProductData.TryAdd(productPosition, item))
        {
            // Debug.Log($"@@@@@@@@ Fail to add Shown Product Data: '{item.name}', '{productPosition}'");
        }
    }

    /// <summary>
    /// 플레이어가 들고 있는 상품 데이터 추가 메서드
    /// </summary>
    /// <param name="item"></param>
    public void AddHangProduct(Product item)
    {
        hangProductData.Add(item);
    }
    #endregion

    #region 재고 저장 데이터 제거
    /// <summary>
    /// 종합 상품 데이터 제거 메서드
    /// </summary>
    public void RemoveProduct(Product item)
    {
        switch (item.CurrentState)
        {
            case ProductState.방치:
                RemoveFloorProduct(item.CellPosition);
                break;
            case ProductState.운반:
                RemoveHangProduct(item);
                break;
            case ProductState.진열:
                RemoveShownProduct(item.CellPosition);
                break;
        }
        currentProductType.Remove(item.ProductType);
    }
    /// <summary>
    /// 바닥에 둔 상품 데이터 제거 메서드
    /// </summary>
    /// <param name="productPosition"></param>
    public void RemoveFloorProduct(Vector2Int productPosition)
    {
        if (!floorProductData.Remove(productPosition))
        {
            // Debug.Log($"@@@@@@@@ Fail to Remove Floor Product Data: '{productPosition}'");
        }
    }

    /// <summary>
    /// 진열된 상품 데이터 제거 메서드
    /// </summary>
    /// <param name="productPosition"></param>
    public void RemoveShownProduct(Vector2Int productPosition)
    {
        if (!shownProductData.Remove(productPosition))
        {
            // Debug.Log($"@@@@@@@@ Fail to Remove Shown Product Data: '{productPosition}'");
        }
    }

    /// <summary>
    /// 플레이어가 들고 있는 상품 데이터 제거 메서드
    /// </summary>
    /// <param name="item"></param>
    public void RemoveHangProduct(Product item)
    {
        if (!hangProductData.Remove(item))
        {
            // Debug.Log($"@@@@@@@@ Fail to Remove Hang Product Data: '{item}'");
        }
    }
    #endregion

    #region 재고 저장 데이터 관리
    public void ResetAllProductData()
    {

    }

    public void ResetFloorProductData()
    {

    }

    public void ResetShownProductData()
    {

    }

    public void HangProductData()
    {

    }
    #endregion
}
