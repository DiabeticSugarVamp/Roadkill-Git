using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Game objects")]
    [SerializeField] private Transform character;
    [SerializeField] private Transform characterModel;
    [SerializeField] private Transform terrainHolder;
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;

    [Header("Terrain objects")]
    [SerializeField] private Sidewalk sidewalkPrefab;
    [SerializeField] private Road roadPrefab;

    [Header("Game parameters")]
    [SerializeField] private float moveDuration = 0.2f;
    [SerializeField] private int spawnDistance = 20;

    enum GameState
    {
        Ready,
        Moving,
        Dead
    }

    private GameState gameState;
    private Vector2Int characterPos;
    private int spawnLocation;
    private List<(float terrainHeight, HashSet<int> locations, GameObject obj)> obstacles = new();
    private int score = 0;

    void Awake()
    {
        NewLevel();
    }

    private void NewLevel()
    {
        gameState = GameState.Ready;

        //reset character position
        characterPos = new Vector2Int(0, -1);
        character.position = new Vector3(0, 0.2f, -1);
        character.GetComponent<Character>().Reset();

        //Reset the score
        score = 0;
        scoreText.text = "0";

        //removes all terrain
        obstacles.Clear();
        foreach (Transform child in terrainHolder)
        {
            Destroy(child.gameObject);
        }

        //reset level and regenerate terrain
        spawnLocation = 0;
        for (int i = 0; i < spawnDistance; i++)
        {
            SpawnObstacle();
        }
    }

    private void SpawnObstacle()
    {
        //more roads as you go further
        float roadProbability = Mathf.Lerp(0.5f, 0.9f, spawnLocation / 50f);

        if (Random.value < roadProbability)
        {
            Road road = Instantiate(roadPrefab, terrainHolder);
            obstacles.Add((0.1f, road.Init(spawnLocation), road.gameObject));
            road.gameObject.name = $"{spawnLocation} - Road";
        } 
        else
        {
            Sidewalk sidewalk = Instantiate(sidewalkPrefab, terrainHolder);
            obstacles.Add((0.2f, sidewalk.Init(spawnLocation), sidewalk.gameObject));
            sidewalk.gameObject.name = $"{spawnLocation} - Sidewalk";
        }

        spawnLocation++;
    }

    private bool inStartArea(Vector2Int location)
    {
        if ((location.y > -5) && (location.y < 0) && (location.x > -6) && (location.x < 6))
        {
            return true;
        }
        return false;
    }

    void Update()
    {
        // allow pressing space when dead
        if (gameState == GameState.Dead)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                NewLevel();

            return;
        }

        // only allow movement when Ready
        if (gameState != GameState.Ready)
            return;

        Vector2Int moveDirection = Vector2Int.zero;

        if (Keyboard.current.wKey.wasPressedThisFrame)
            moveDirection.y = 1;
        else if (Keyboard.current.sKey.wasPressedThisFrame)
            moveDirection.y = -1;
        else if (Keyboard.current.aKey.wasPressedThisFrame)
            moveDirection.x = -1;
        else if (Keyboard.current.dKey.wasPressedThisFrame)
            moveDirection.x = 1;

        if (moveDirection != Vector2Int.zero)
        {
            Vector2Int destination = characterPos + moveDirection;

            if (inStartArea(destination) ||
                ((destination.y >= 0) && !obstacles[destination.y].locations.Contains(destination.x)))
            {
                characterPos = destination;
                StartCoroutine(MoveCharacter());

                if ((destination.y + 1) > score)
                {
                    score = destination.y + 1;
                    scoreText.text = $"{score}";
                }
            }

            while (obstacles.Count < (characterPos.y + spawnDistance))
                SpawnObstacle();
                
                int oldIndex = characterPos.y - spawnDistance;
            if ((oldIndex >= 0) && (obstacles[oldIndex].obj != null)) 
            {
                Destroy(obstacles[oldIndex].obj);
            }
        }

        //camera follow
        Vector3 cameraPos = new(character.position.x + 2, 4, character.position.z - 3);

        //limit camera follow in x direction
        cameraPos.x = Mathf.Clamp(cameraPos.x, -1f, 5f);

        Camera.main.transform.position = cameraPos;
         

        //if we've gone too far back, reset
        if (characterPos.y < (score - 4 ))
        {
            character.GetComponent<Character>().Kill(character.position + new Vector3(0, 0.2f, 0.5f));
        }
    }

    

    private IEnumerator MoveCharacter()
    {
        gameState = GameState.Moving;
        float elapsedTime = 0f;

        float yHeight = 0.2f;
        if (characterPos.y >= 0)
        {
            yHeight = obstacles[characterPos.y].terrainHeight;
        }

        Vector3 startPos = character.position;
        Vector3 endPos = new Vector3(characterPos.x, yHeight, characterPos.y);

        Quaternion startRotation = characterModel.localRotation;

        while (elapsedTime < moveDuration)
        {
            float percent = elapsedTime / moveDuration;

            Vector3 newPos = Vector3.Lerp(startPos, endPos, percent);
            newPos.y = yHeight + (0.5f * Mathf.Sin(Mathf.PI * percent));
            character.position = newPos;

            Vector3 rotation = characterModel.localRotation.eulerAngles;
            characterModel.localRotation = Quaternion.Euler(-5f * Mathf.PI * Mathf.Cos(Mathf.PI * percent), rotation.y, rotation.z);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        character.position = endPos;

        if (gameState == GameState.Moving)
        {
            gameState = GameState.Ready;
        }
    }

    public void PlayerCollision()
    {
        if (gameState == GameState.Dead) return;
        gameState = GameState.Dead;
    }

}

            

