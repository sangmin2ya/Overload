using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubmissionUIManager : Singleton<SubmissionUIManager>
{
    [Header("UI References")]
    [SerializeField] private Transform[] submissionContainers; // ? œì¶? ëª©ë¡?„ ?‘œ?‹œ?•  ì»¨í…Œ?´?„ˆ (2ê°?)
    [SerializeField] private GameObject itemIconPrefab; // ?•„?´?…œ ?•„?´ì½? ?”„ë¦¬íŒ¹

    private NetworkSubmissionGenerator submissionGenerator; // ? œì¶? ëª©ë¡ ?ƒ?„±ê¸? ì°¸ì¡°

    private void Awake()
    {
        submissionGenerator = GetComponent<NetworkSubmissionGenerator>();
        if (submissionGenerator == null)
        {
            Debug.LogError("SubmissionGenerator component not found!");
        }
    }

    // ? œì¶? ëª©ë¡ UI ?—…?°?´?Š¸
    public void UpdateSubmissionUI(List<List<ProductType>> currentSubmissions)
    {
        // ìµœë?? 2ê°œì˜ ? œì¶? ëª©ë¡?„ UI?— ?‘œ?‹œ
        for (int i = 0; i < submissionContainers.Length; i++)
        {
            // ì»¨í…Œ?´?„ˆ ?‚´ ëª¨ë“  ??‹ ?˜¤ë¸Œì ?Š¸ ? œê±?
            foreach (Transform child in submissionContainers[i])
            {
                Destroy(child.gameObject);
            }

            // ? œì¶? ëª©ë¡?´ ì¡´ì¬?•˜ë©? ?‘œ?‹œ
            if (i < currentSubmissions.Count)
            {
                DisplaySubmission(submissionContainers[i], currentSubmissions[i]);
            }
        }
    }

    // ?Š¹? • ? œì¶? ëª©ë¡?„ ì§?? •?œ ì»¨í…Œ?´?„ˆ?— ?‘œ?‹œ
    private void DisplaySubmission(Transform panel, List<ProductType> products)
    {
        // ? œì¶? ëª©ë¡ ?‚´?˜ ê°? ?•„?´?…œ?„ ?‘œ?‹œ
        foreach (var product in products)
        {
            GameObject uiProductObj = Instantiate(itemIconPrefab, panel);
            uiProductObj.GetComponentInChildren<ProductSprite>().SetProductDesign(product);
        }
    }

    // public void OnSubmissionRemoved()
    // {
    //     UpdateSubmissionUI();
    // }
}