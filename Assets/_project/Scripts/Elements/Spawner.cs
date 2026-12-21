using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    
    public GameObject greenPrefab;
    public GameObject redPrefab;
    [SerializeField]private float _delay;
    [SerializeField] private float _redDelay;
    private Vector3 _randomPos;
    [Header("Scripts")]
    public GameDirector gameDirector;
    private void Start()
    {
        //_delay = .25f; Inspectorda verilen değeri ezer!
        StartCoroutine(PointSpawner());
        StartCoroutine(RedPointSpawner());
    }

    IEnumerator PointSpawner()
    {
        while (true)
        {
            if (gameDirector.timeManager.gameTime < 3) _delay = 1.75f;
            else if (gameDirector.timeManager.gameTime >= 3 && gameDirector.timeManager.gameTime < 6) _delay = 1;

            _randomPos.x = UnityEngine.Random.Range(-3.8f, 3.8f);
            _randomPos.y = 6.1f;
            _randomPos.z = 0;
            GameObject greenCircle = Instantiate(greenPrefab, _randomPos, Quaternion.identity);
            
            yield return new WaitForSeconds(_delay);

        }
    }
    IEnumerator RedPointSpawner()
    {
        while (true)
        {
            _randomPos.x = UnityEngine.Random.Range(-3.8f, 3.8f);
            _randomPos.y = 6.1f;
            _randomPos.z = 0;
            GameObject redCircle = Instantiate(redPrefab, _randomPos, Quaternion.identity);

            yield return new WaitForSeconds(_redDelay);

        }
    }
}
