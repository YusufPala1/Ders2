using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField]private float _delay;
    [SerializeField] private float _redDelay;
    private Vector3 _randomPos;
    [Header("Positining")]
    public float MaxX;
    public float MinX;
    [Header("Object Pool")]
    public List<GameObject> greenCirclePool;
    public List<GameObject> redCirclePool;
    public List<GameObject> _2xBuffPool;

    [Header("Scripts")]
    public GameDirector gameDirector;
    public void StartSpawners()
    {
        StartCoroutine(PointSpawner());
        StartCoroutine(RedPointSpawner());
        StartCoroutine(_2xBufPointSpawner());
    }
    IEnumerator PointSpawner()
    {
        while (true)
        {
            //if (gameDirector.timeManager.gameTime < 3) _delay = 1.75f;
            //else if (gameDirector.timeManager.gameTime >= 3 && gameDirector.timeManager.gameTime < 6) _delay = 1;

            _randomPos.x = UnityEngine.Random.Range(MinX, MaxX);
            _randomPos.y = 6.1f;
            _randomPos.z = 0;
            GameObject greenCircle = GetAvailableGreenCircle();
            greenCircle.transform.position = _randomPos;
            greenCircle.transform.rotation = Quaternion.identity;
            greenCircle.SetActive(true);

            yield return new WaitForSeconds(_delay);

        }
    }
    IEnumerator RedPointSpawner()
    {
        while (true)
        {
            yield return new WaitForSeconds(_redDelay);

            _randomPos.x = UnityEngine.Random.Range(MinX, MaxX);
            _randomPos.y = 6.1f;
            _randomPos.z = 0;
            GameObject redCircle = GetAvailableRedCircle();
            redCircle.transform.position = _randomPos;
            redCircle.transform.rotation = Quaternion.identity;
            redCircle.SetActive(true);


        }
    }
    IEnumerator _2xBufPointSpawner()
    {
        while (true)
        {
            float randomDelay = UnityEngine.Random.Range(5f, 15f);
            yield return new WaitForSeconds(randomDelay);

            _randomPos.x = UnityEngine.Random.Range(MinX, MaxX);
            _randomPos.y = 6.1f;
            _randomPos.z = 0;
            GameObject _2xBuff = GetAvailable2xBuffCircle();
            _2xBuff.transform.position = _randomPos;
            _2xBuff.transform.rotation = Quaternion.identity;
            _2xBuff.SetActive(true);
        }
    }
    GameObject GetAvailableGreenCircle()
    {
        for(int i = 0; i < greenCirclePool.Count; i++)
        {
            if (greenCirclePool[i].activeSelf ==false) return greenCirclePool[i];
        }
        return null;
    }
    GameObject GetAvailableRedCircle()
    {
        for (int i = 0; i < redCirclePool.Count; i++)
        {
            if (redCirclePool[i].activeSelf == false) return redCirclePool[i];
        }
        return null;
    }
    GameObject GetAvailable2xBuffCircle()
    {
        for (int i = 0; i < _2xBuffPool.Count; i++)
        {
            if (_2xBuffPool[i].activeSelf == false) return _2xBuffPool[i];
        }
        return null;
    }
}
