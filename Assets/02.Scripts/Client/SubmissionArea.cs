using UnityEngine;
using System.Collections.Generic;
using Photon.Pun;

namespace Game.Client
{
    public class SubmissionArea : MonoBehaviour
    {
        [Header("제출 영역에 있는 제품들")]
        [SerializeField]
        private List<Product> productsInSubmissionArea = new List<Product>();
        private NetworkSubmissionGenerator _submissionGenerator;
        
        void Start()
        {
            _submissionGenerator = NetworkSubmissionGenerator.Instance;
        }
        void Update()
        {
            if (PhotonNetwork.IsMasterClient)
            {
                CheckSubmission();
            }
        }
        private void CheckSubmission()
        {
            List<List<ProductType>> tempExistingSubmissions = _submissionGenerator.GetExistingSubmissions();
            foreach (var submission in tempExistingSubmissions)
            {
                // 제출할 아이템 갯수보다 제출 영역에 있는 아이템 갯수가 적으면 다음 제출 목록으로 넘어감
                if (submission.Count > productsInSubmissionArea.Count)
                {
                    continue;
                }
                List<Product> tempMatchProducts = new List<Product>(); //일치하는 (제출 예정인) 제품들
                bool isCorrect = true; // 제출 목록이 전부 만족되었는지 확인
                foreach (var productType in submission)
                {
                    bool isMatched = false;
                    //제출 목록에 있는 제품들과 제출 영역에 있는 제품들을 비교
                    foreach (var product in productsInSubmissionArea)
                    {
                        if (product.GetComponent<PhotonView>().IsMine && productType.IsCorrect(product.ProductType) && !tempMatchProducts.Contains(product))
                        {
                            isMatched = true;
                            tempMatchProducts.Add(product);
                            break;
                        }
                    }
                    //만약 하나라도 일치하는 제품이 없다면 제출 실패
                    if (!isMatched)
                    {
                        isCorrect = false;
                        break;
                    }
                }

                if (isCorrect)
                {
                    foreach (var product in tempMatchProducts)
                    {
                        productsInSubmissionArea.Remove(product);
                        StorageManager.Instance.RemoveProduct(product);
                        PhotonNetwork.Destroy(product.gameObject);
                    }
                    _submissionGenerator.RemoveSubmission(submission);
                    Debug.Log("<color=green><b>제출 성공</b></color>");
                    break;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Item"))
            {
                Product product = collision.GetComponent<Product>();
                if (!productsInSubmissionArea.Contains(product) && PhotonNetwork.IsMasterClient)
                {
                    productsInSubmissionArea.Add(product);
                    Debug.Log($"<color=green>{product.name} 제출</color>");
                }
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Item"))
            {
                Product product = collision.GetComponent<Product>();
                if (productsInSubmissionArea.Contains(product) && PhotonNetwork.IsMasterClient)
                {
                    productsInSubmissionArea.Remove(product);
                    Debug.Log($"<color=green>{product.name} 제출 취소</color>");
                }
            }
        }
    }
}