using Photon.Pun;
using UnityEngine;

/// <summary>
/// 다른 클래스에서 상속받아 템플릿을 이용해 싱글톤을 만들 수 있게 해주는 클래스
/// </summary>
/// <typeparam name="T">클래스명</typeparam>
public class Singleton<T> : MonoBehaviourPunCallbacks where T : MonoBehaviourPunCallbacks
{
    private static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<T>();
                if (instance == null)
                {
                    GameObject obj = new GameObject();
                    obj.name = typeof(T).Name;
                    instance = obj.AddComponent<T>();
                }
            }
            return instance;
        }
    }
}