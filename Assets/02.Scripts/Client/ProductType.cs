using System;
using UnityEngine;

[Serializable]
public class ProductType
{
    public ProductFruitType FruitType;
    public ProductColor BackgroundColor;
    public ProductColor FruitColor;
    public String AlphaType;
    /// <summary>
    /// 제품 타입이 일치하는지 확인
    /// </summary>
    public bool IsCorrect(ProductType productType)
    {
        return FruitType == productType.FruitType &&
                BackgroundColor == productType.BackgroundColor &&
                FruitColor == productType.FruitColor &&
                AlphaType == productType.AlphaType;
    }
}
[Serializable]
public enum ProductFruitType
{
    사과,
    바나나,
    메론,
    수박,
    오렌지,
    딸기,
    파인애플,
    블루베리,
    포도
}
[Serializable]
public enum ProductColor
{
    빨강,
    노랑,
    초록,
    파랑,
}