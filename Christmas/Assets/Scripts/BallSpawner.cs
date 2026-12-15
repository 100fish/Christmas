using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallSpawner : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI[] debugTexts;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject spawnObject;
    [SerializeField] private bool spawning;

    [SerializeField] private float spawnTime;
    private float spawnTimer;

    private List<Ball> balls = new List<Ball>();

    #region input setup
    private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        playerInput.Enable();
        playerInput.Standard.Start.performed += UpdateSpawning;
        playerInput.Standard.Scroll.performed += UpdateSpawnTime;
    }

    private void OnDisable()
    {
        playerInput.Disable();
        playerInput.Standard.Start.performed -= UpdateSpawning;
        playerInput.Standard.Scroll.performed -= UpdateSpawnTime;
    }
    #endregion

    private void Start()
    {
        spawnTimer = 0;
    }

    private void Update()
    {
        if (!spawning)
            return;
        
        if(spawnTimer < spawnTime)
        {
            spawnTimer += Time.deltaTime;
        }
        else
        {
            SpawnObject();
            spawnTimer = 0;
        }

        UpdateDebugTexts();
    }

    private void SpawnObject()
    {
        
        balls.Add(Instantiate(spawnObject, spawnPoint.position, Random.rotation).GetComponent<Ball>());
    }

    private void UpdateSpawning(InputAction.CallbackContext context)
    {
        spawning = !spawning;
    }

    private void UpdateSpawnTime(InputAction.CallbackContext context)
    {
        spawnTime += playerInput.Standard.Scroll.ReadValue<Vector2>().y * 0.01f;
    }

    private void UpdateDebugTexts()
    {
        foreach (TextMeshProUGUI tmp in debugTexts)
        {
            tmp.text =
            $"SpawnTime: {spawnTime}\n" +
            $"SpawnTimer: {spawnTimer}\n";
        }
    }
}
