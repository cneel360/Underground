using UnityEngine;

public class UpdateQuestState : MonoBehaviour
{
    public QuestManager m;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void updatequeststate(int qid)
    {
        QuestObject q = m.GetQuest(qid);
        q.queststate = 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
