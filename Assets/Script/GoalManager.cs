using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalManager : MonoBehaviour
{
    bool isGoal;
    public TextMeshProUGUI timeText;
    float goalTime;
    void Start()
    {
        timeText.text = "Time:00:000";
    }

    void Update()
    {
        if (!isGoal)
        {
            goalTime += Time.deltaTime;
        }
        else
        {
            Invoke("GoTop", 2.0f);
        }
        timeText.text = "Time:" + goalTime.ToString("00.000");
    }
    void OnTriggerEnter(Collider other)
    {
        if (PlayerPrefs.GetFloat("goalTime", 9999.0f) > goalTime)
        {
            isGoal = true;
            PlayerPrefs.SetFloat("goalTime", goalTime);
        }
    }
    void GoTop()
    {
        Debug.Log("Clear");
        SceneManager.LoadScene(0);
    }
}
