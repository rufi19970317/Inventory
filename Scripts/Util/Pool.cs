using System.Collections.Generic;
using UnityEngine;

public class Pool
{ 
    Dictionary<string, Queue<GameObject>> _pool = new Dictionary<string, Queue<GameObject>>();
    Transform _root;

    public Pool()
    {
        _root = new GameObject("root").transform;
    }

    // 프리팹을 통한 생성
    public void CreatePool(GameObject go, int count = 20)
    {
        if (_pool.ContainsKey(go.name)) return;
        _pool.Add(go.name, new Queue<GameObject>());

        for (int i = 0; i < count; i++)
        {
            GameObject newGo = GameObject.Instantiate(go, _root);
            newGo.name = go.name;
            newGo.gameObject.SetActive(false);
            _pool[go.name].Enqueue(newGo);

        }
    }

    // 프리팹을 이용하여 push 및 pop을 할 수 있도록
    public void Push(GameObject go)
    {
        if (!_pool.ContainsKey(go.name))
        {
            GameObject.Destroy(go);
            return;
        }

        go.transform.SetParent(_root);
        go.gameObject.SetActive(false);
        _pool[go.name].Enqueue(go);
    }

    public GameObject Pop(GameObject go, Transform parent = null)
    {
        if (!_pool.ContainsKey(go.name))
        {
            return GameObject.Instantiate(go);
        }

        // pool이 비었을 경우, 추가 생성
        if (_pool[go.name].Count == 0)
        {
            GameObject newGo = GameObject.Instantiate(go, _root);
            newGo.name = go.name;
            newGo.gameObject.SetActive(false);
            _pool[go.name].Enqueue(newGo);
        }

        GameObject popGo = _pool[go.name].Dequeue();

        popGo.transform.SetParent(parent);

        return popGo;
    }

    // 수동 풀 제거
    public void Clear()
    {
        foreach (Transform child in _root)
        {
            GameObject.Destroy(child.gameObject);
        }

        _pool.Clear();
    }
}
