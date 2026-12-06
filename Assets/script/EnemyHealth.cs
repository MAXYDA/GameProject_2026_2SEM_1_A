using UnityEngine;
using System;
using System.Collections;
using Unity.VisualScripting;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;            //초기 최대 체력
    [SerializeField] private int currentHealth;             //현재 남아 있는 체력

    //아이템 드롭 관련 변수 추가
    [SerializeField] private GameObject dropItemPrefabs;
    [SerializeField] private Vector3 dropOffest = new Vector3(0f, 0.5f, 0f);
    private bool isDead;

    [SerializeField] private float deathDuration = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;      //중복 사망 처리 추가
        currentHealth -= damage;
        Debug.Log(name + "남은 체력" + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
        else
        {
            EnemyAI enemyAI = GetComponent<EnemyAI>();
            if (enemyAI != null) enemyAI.ReactToHit();
        }
    }
    private IEnumerator Die()               //사망시 드롭 아이템을 생성 한다.
    {
        isDead = true;
        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null && enemyAI.StopforDeath())
        {
            yield return new WaitForSeconds(deathDuration);
        }

        if (dropItemPrefabs != null)
        {
            Instantiate(dropItemPrefabs, transform.position + dropOffest, Quaternion.identity);
        }

        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
