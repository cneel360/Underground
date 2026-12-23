using UnityEngine;
using UnityEngine.InputSystem.Layouts;

public class questcompletion : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string message;
    public UpdateQuestState uqs;
    public QuestManager m;
    public  bool usetrigger;
    public int qid;

    void Start()
    {
        
    }
    void cd( string msg)
    {
        QuestObject q = m.GetQuest(qid);
        q.description = msg;
    }
    void OnTriggerEnter(Collider other)
    {
        if (usetrigger)
        {
            if (other.CompareTag("Player"))
            {
                cd(message);
                uqs.updatequeststate(qid);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
