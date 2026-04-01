using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    public int count;
    GameObject firstRoom;
    GameObject secondRoom;
    public Timer timer;

    [SerializeField] int NumberOfEnemiesFirstRoom;
    [SerializeField] int NumberOfEnemiesSecondRoom;
    [SerializeField] int NumberOfEnemiesLastRoom;
    [SerializeField] AudioManager audioManager;

    public Transform firstRoomCheckPoint;
    public Transform secondRoomCheckPoint;
    public Transform lastRoomCheckPoint;

    private MasterCheckPoint mcp;


    private void Start()
    {
        firstRoom = GameObject.Find("firstRoomDoors");
        secondRoom = GameObject.Find("SecondRoomDoors");
        audioManager = GameObject.FindGameObjectWithTag("audio").GetComponent<AudioManager>();
        timer = GameObject.Find("Canvas game").GetComponent<Timer>();

        mcp = GameObject.FindGameObjectWithTag("mcp").GetComponent<MasterCheckPoint>();
    }


    public void CountUpdate()
    {
        count++;

        Debug.Log("count:" + count);

        //first door
        if (count == NumberOfEnemiesFirstRoom && mcp.LastCheckPointPos == firstRoomCheckPoint.transform.position)
        {
            firstRoom.SetActive(false);
            audioManager.PlaySfx(audioManager.DoorOpen);
        }
        //second door
        else if (count == NumberOfEnemiesSecondRoom && mcp.LastCheckPointPos == secondRoomCheckPoint.transform.position)
        {
            secondRoom.SetActive(false);
            audioManager.PlaySfx(audioManager.DoorOpen);
        }
        //end level
        else if (count == NumberOfEnemiesLastRoom && mcp.LastCheckPointPos == lastRoomCheckPoint.transform.position)
        {
            timer.SaveTime();
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
        }

    }


    public void AfterDeath()
    {
        //just died in the second room
        if (mcp.LastCheckPointPos == secondRoomCheckPoint.transform.position)
        {
            Debug.Log("entra");
            count = NumberOfEnemiesFirstRoom;
            Debug.Log("count:" + count);

        }
        //died last room
        else if (mcp.LastCheckPointPos == lastRoomCheckPoint.transform.position)
        {
            count = NumberOfEnemiesSecondRoom;
            Debug.Log("count:" + count);

        }
    }

}
