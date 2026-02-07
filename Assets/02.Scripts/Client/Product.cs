using System.Collections;
using Game.Client;
using UnityEngine;

public class Product : MonoBehaviour
{
    private Rigidbody2D _rb;
    private BoxCollider2D _collider;
    private Coroutine _snappingTimerCoroutine = null;
    private ProductType _productType;
    public ProductType ProductType => _productType;
    [Tooltip("재고 스프라이트 디자인")]
    [SerializeField] private ProductSprite productSprite;
    
    public ProductState CurrentState { get; private set; }
    public Vector2Int CellPosition { get; private set; }        // 스내핑 시 그리드 좌표

    [Header("Snapping")]
    [Tooltip("스내핑 조건: 최소속도 유지 시간")]
    [SerializeField] private float snappingMinTime = 0.3f;
    [Tooltip("스내핑 조건: 최소 속도")]
    [SerializeField] private float snappingMinVelocity = 0.1f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
        
        _productType = productSprite.RandomizeDesign();
        
        CurrentState = ProductState.운반;
        StorageManager.Instance.IncreaseProductCount(_productType);
        StorageManager.Instance.AddHangProduct(this);
    }

    private void Update()
    {
        if (!_rb.isKinematic && _rb.velocity.magnitude <= snappingMinVelocity && _snappingTimerCoroutine == null)
        {
            _snappingTimerCoroutine = StartCoroutine(IE_SnappingTimer());
        }
    }

    /// <summary>
    /// 해당 재고의 상태(ProductState) 변경 메서드
    /// </summary>
    /// <param name="productState">변경할 State</param>
    public void SetState(ProductState productState)
    {
        CurrentState = productState;
        SetPhysicTypeDynamic(false);
        
        StopAllCoroutines();
        _snappingTimerCoroutine = null;
        
        switch (CurrentState)
        {
            case ProductState.방치:
                SnapToGrid();
                _collider.isTrigger = false;
                // productSprite.SetAlpha(1);
                break;
            case ProductState.운반:
                _collider.isTrigger = false;
                // productSprite.SetAlpha(1);
                if (StorageManager.Instance.CheckFloorProduct(CellPosition + Vector2Int.up))
                {
                    Product aboveProduct = StorageManager.Instance.GetFloorProduct(CellPosition + Vector2Int.up);

                    StorageManager.Instance.RemoveFloorProduct(aboveProduct.CellPosition);
                    aboveProduct.SetState(ProductState.운반);
                    aboveProduct.SetPhysicTypeDynamic(true);
                    StorageManager.Instance.AddHangProduct(aboveProduct);
                }
                break;
            case ProductState.진열:
                SnapToGrid();
                _collider.isTrigger = true;
                // productSprite.SetAlpha(0.5f);
                break;
        }
    }
    
    /// <summary>
    /// 진열용 상태 설정
    /// </summary>
    public void SetState(ProductState productState, Vector2 cellPosition)
    {
        CurrentState = productState;
        SetPhysicTypeDynamic(false);

        _collider.isTrigger = true;

        ResetMovementAndRotation();
        Vector2 pos = cellPosition;
        transform.position = pos;
        CellPosition = (Vector2Int)GridManager.Instance.WorldToCell(pos);

        // Debug.Log("<color=green>고정 위치: " + pos + "</color>");
    }
    
    /// <summary>
    /// 재고의 리지드바디 속성 변경
    /// </summary>
    /// <param name="isDynamic">Dynamic으로 설정할 것인지</param>
    public void SetPhysicTypeDynamic(bool isDynamic)
    {
        if (isDynamic)
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.freezeRotation = false;
        }
        else
        {
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.freezeRotation = true;
        }
    }

    private void SnapToGrid()
    {
        Vector2 pos = new Vector2(Mathf.Round(transform.position.x + 0.5f) - 0.5f, Mathf.Round(transform.position.y + 0.5f) - 0.5f);
        transform.position = pos;
        CellPosition = (Vector2Int)GridManager.Instance.WorldToCell(transform.position);
        ResetMovementAndRotation();
        // Debug.Log("<color=green>고정 위치: " + pos + "</color>");
    }

    private void ResetMovementAndRotation()
    {
        _rb.totalTorque = 0;
        transform.eulerAngles = Vector3.zero;
        _rb.velocity = Vector3.zero;
        _rb.totalForce = Vector2.zero;
    }

    /// <summary>
    /// 상품의 밑에이 있는지 확인
    /// </summary>
    /// <returns></returns>
    private bool DetectSpaceBelow()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position + Vector3.down, Vector2.zero);
        if (hit.collider != null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private IEnumerator IE_SnappingTimer()
    {
        float timer = 0f;

        while (timer < snappingMinTime)
        {
            if (_rb.velocity.magnitude > snappingMinVelocity)
            {
                // 속도가 다시 증가하면 체크 중단
                _snappingTimerCoroutine = null;
                yield break;
            }
            timer += Time.deltaTime;
            yield return null;
        }

        // 1초 동안 속도가 낮으면 그리드에 스내핑
        SnapToGrid();

        // 밑에 빈 공간이 없으면 방치로 상태 변경
        if (!DetectSpaceBelow())
        {
            StorageManager.Instance.RemoveHangProduct(this);
            _snappingTimerCoroutine = null;
            StorageManager.Instance.AddFloorProduct(this, CellPosition);

            GetComponent<NetworkItem>().SetIdleState();
        }
        else
        {
            SetPhysicTypeDynamic(true);
            _snappingTimerCoroutine = null;
        }
    }
}

public enum ProductState
{
    방치,
    운반,
    진열
}