using System;
using TMPro;
using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class ProductSprite : MonoBehaviour
{
    [SerializeField] private ProductType productType;
    [Header("리소스")]
    [SerializeField] private Sprite[] fruitSprites;
    [SerializeField] private String[] alphaTexts;
    [Header("컴포넌트")]
    [SerializeField] private SpriteRenderer fruitSpriteRenderer;
    [SerializeField] private SpriteRenderer backgroundSpriteRenderer;
    [SerializeField] private TextMeshPro alphaText;

    private void Init()
    {
        fruitSpriteRenderer.sprite = fruitSprites[(int)productType.FruitType];
        switch (productType.BackgroundColor)
        {
            case ProductColor.빨강:
                backgroundSpriteRenderer.color = new Color(1, 0, 0);
                break;
            case ProductColor.노랑:
                backgroundSpriteRenderer.color = new Color(1, 1, 0);
                break;
            case ProductColor.초록:
                backgroundSpriteRenderer.color = new Color(0, 1, 0);
                break;
            case ProductColor.파랑:
                backgroundSpriteRenderer.color = new Color(0, 0, 1);
                break;
        }
        switch (productType.FruitColor)
        {
            case ProductColor.빨강:
                fruitSpriteRenderer.color = new Color(1, 0, 0);
                break;
            case ProductColor.노랑:
                fruitSpriteRenderer.color = new Color(1, 1, 0);
                break;
            case ProductColor.초록:
                fruitSpriteRenderer.color = new Color(0, 1, 0);
                break;
            case ProductColor.파랑:
                fruitSpriteRenderer.color = new Color(0, 0, 1);
                break;
        }
        alphaText.text = productType.AlphaType;
    }

    public void SetProductDesign(ProductType type)
    {
        productType = type;
        Init();
    }

    public ProductType GetProductType()
    {
        return productType;
    }

    /// <summary>
    /// 상품의 디자인을 랜덤 지정 메서드, 현재 과일 색상은 모두 흰색으로 처리
    /// </summary>
    /// <returns>랜덤으로 지정된 상품 ProductType</returns>
    public ProductType RandomizeDesign()
    {
        // 랜덤 색상 지정
        productType.FruitType = (ProductFruitType)Random.Range(0, fruitSprites.Length);
        productType.BackgroundColor = (ProductColor)Random.Range(0, Enum.GetValues(typeof(ProductColor)).Length);
        productType.FruitColor = (ProductColor)Random.Range(0, Enum.GetValues(typeof(ProductColor)).Length);
        // productType.FruitColor = Color.white;

        productType.AlphaType = alphaTexts[Random.Range(0, alphaTexts.Length)];

        // 랜덤 지정한 데이터로 초기화
        Init();

        return productType;
    }

    // 스프라이트의 알파값 변경
    public void SetAlpha(float alpha)
    {
        Color fruitColor = fruitSpriteRenderer.color;
        fruitSpriteRenderer.color = new Color(fruitColor.r, fruitColor.g, fruitColor.b, alpha);
        Color backgroundColor = backgroundSpriteRenderer.color;
        backgroundSpriteRenderer.color = new Color(backgroundColor.r, backgroundColor.g, backgroundColor.b, alpha);
    }
}