using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [Header("아이템 정보")]
    [SerializeField] private string itemName = "아이템";
    [SerializeField] private int amount = 1;
    [SerializeField] QuestManager questManager;
    [Header("화면 연출")]
    [SerializeField] private float rotaionSpeed = 60f;
    [SerializeField] private float floatingHeight = 0.15f;
    [SerializeField] private float floatingSpeed = 2f;
    private Vector3 startPosition;

    public void Awake()
    {
        questManager = FindFirstObjectByType<QuestManager>();
    }
    private void Start()
    {
        startPosition = transform.position;
    }
    private void Update()
    {
        //아이템을 천천히 회전 시킨다
        transform.Rotate(Vector3.up, rotaionSpeed*Time.deltaTime,Space.World);
        //아이템을 위아래로 움직인다
        float y = Mathf.Sin(Time.time * floatingSpeed) * floatingHeight;
        transform.position = startPosition + Vector3.up * y;
    }
    public void Collect()
    {
        Debug.Log(itemName + "" + amount + "개 획득");
        questManager.AddQuestItem(itemName, amount);
        Destroy(gameObject);
    }
    public string GetItemName()
    {
        return itemName;
    }
}
