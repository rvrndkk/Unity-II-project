using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int maxHealth = 100; 
    public int currentHealth;
    [Header("Current State")]
    public Room currentRoom;
    public Transform player;

    public float playerSpeed = 5;
    [Header("Camera Settings")]
    [SerializeField] private bool smoothCamera = true;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        currentHealth = maxHealth;
    }
    public void PickUpArtifact(ArtifactData data)
{

    playerSpeed *= data.speedMultiplier;
    maxHealth += data.healthBonus;
    

    SaveData currentSave = SaveManager.LoadGame();
    currentSave.collectedArtifactNames.Add(data.artifactName);
    SaveManager.SaveGame(currentSave);
}
    public void MoveToRoom(Room newRoom, Vector3 spawnPos)
    {
        if (newRoom == null || player == null) 
        {
            Debug.LogWarning("MoveToRoom: Отсутствует ссылка на комнату или игрока!");
            return;
        }


        player.transform.position = spawnPos;
        

        currentRoom = newRoom;

        currentRoom.OnEnter();

        UpdateCamera(spawnPos);

        if (MinimapManager.Instance != null)
            MinimapManager.Instance.UpdateMap(currentRoom.gridPos);
            
        Debug.Log($"Переход в комнату: {currentRoom.gridPos}");
    }

    private void UpdateCamera(Vector3 targetPos)
    {

        if (Camera.main != null)
        {
            Vector3 camPos = targetPos;
            camPos.z = -10f;
            
            if (!smoothCamera)
            {
                Camera.main.transform.position = camPos;
            }

        }
    }

    public void WinGame()
    {
        Debug.Log("YOU WIN!");
        Time.timeScale = 1f; 
    }
}
