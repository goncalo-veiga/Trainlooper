using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    /* ---------- Resource storage ---------- */
    [Serializable]
    public class Resource
    {
        public int current;
        public int max;
        public float perSecond;   // only for consumables (food, water, wood)
    }

    [Header("Resources")]
    public Resource passengers = new() { current = 10, max = 100 };
    public Resource coal = new() { current = 500, max = 500, perSecond = 0.2f };
    public Resource food = new() { current = 500, max = 500, perSecond = 0.2f };
    public Resource water = new() { current = 500, max = 500, perSecond = 0.25f };
    public Resource wood = new() { current = 0, max = 1000, perSecond = 0.0f};
    public bool canBurn = false;
    public bool alienAttack = false;
    public bool proceedAttack = false;

    [Header("Other")]
    [Range(0, 100)] public float damage = 100f;   // 100 = perfect
    public GameObject[] aliens;
    public float gracePeriod = 9f;
    public float alienTimer = 0f;
    public bool canBuzzSaw = false;
    public bool canFirefight = false;
    public GameObject gameOverCanvas;

    readonly Dictionary<ResourceType, Resource> dict = new();

    /* ---------- Tick ---------- */
    const float TICK_INTERVAL = 2f;
    float nextTickTime;
    bool gameOver;

    /* ---------- Unity ---------- */
    void Awake()
    {
        I = this;
        MusicManager.I.SetLoopingEffect(true);
        dict[ResourceType.Passengers] = passengers;
        dict[ResourceType.Coal] = coal;
        dict[ResourceType.Food] = food;
        dict[ResourceType.Water] = water;
        dict[ResourceType.Wood] = wood;
        ClearAliens();
    }
    void Start() => nextTickTime = Time.time + TICK_INTERVAL;

    void Update()
    {
        if (gameOver) return;

        if (Time.time >= nextTickTime)
        {
            nextTickTime += TICK_INTERVAL;

            Add(ResourceType.Food, -Mathf.RoundToInt(food.perSecond * TICK_INTERVAL * passengers.current/2f));
            Add(ResourceType.Water, -Mathf.RoundToInt(water.perSecond * TICK_INTERVAL * passengers.current/1.5f));
            Add(ResourceType.Coal, -Mathf.RoundToInt(coal.perSecond * TICK_INTERVAL));
            if (canBurn && ((float) coal.current/ (float) coal.max <= 0.25f))
            {
                int woodBurnt = Mathf.RoundToInt(wood.perSecond * TICK_INTERVAL);
                Add(ResourceType.Wood, -woodBurnt);
                Add(ResourceType.Coal, Mathf.RoundToInt(woodBurnt * 0.6f));
            }

            // starvation
            if (passengers.current > 0 && (food.current == 0 || water.current == 0)) 
                Add(ResourceType.Passengers, -1);

            if (alienAttack)
            {
                ActiveAliens();
                while (alienTimer < gracePeriod)
                {
                    if (Train.I.speedKmh <= 10f)
                    {
                        //Debug.Log("Train stopped – alien leaves.");
                        alienAttack = false;
                        alienTimer = 0f;
                        proceedAttack = false;
                        ClearAliens();
                        break;
                    }
                    proceedAttack = true;
                    alienTimer += 1f;
                }
                
            }
            if (proceedAttack) {

                //Debug.Log("Train did not stop – alien attack!");
                damage -= 25f;
                alienTimer = 0f;
                alienAttack = false;
                proceedAttack = false;
                ClearAliens();
            }

            if (canFirefight && damage <= 25f)
            {
                float dmgRatio = (100f - damage) / 100f;
                Add(ResourceType.Water, -Mathf.RoundToInt(water.current * dmgRatio/2));
                damage = 80f;
                canFirefight = false;
            }
        }

        if (passengers.current <= 0 || coal.current <= 0 || damage <= 0f)
            TriggerGameOver();
    }
    public void ClearAliens()
    {
        foreach (GameObject alien in aliens)
        {
            alien.SetActive(false);
        }
    }

    public void ActiveAliens()
    {
        foreach (GameObject alien in aliens)
        {
            alien.SetActive(true);
        }
    }

    public void Add(ResourceType type, int amount, bool changeMax = false)
    {
        if (!dict.TryGetValue(type, out var res)) return;

        if (changeMax)
        {
            res.max = Mathf.Max(0, res.max + amount);
            res.current = Mathf.Clamp(res.current, 0, res.max);
        }
        else
        {
            res.current = Mathf.Clamp(res.current + amount, 0, res.max);
        }
    }

    public int Get(ResourceType type) =>
        dict.TryGetValue(type, out var res) ? res.current : 0;

    public int GetMax(ResourceType type) =>
        dict.TryGetValue(type, out var res) ? res.max : 0;


    void TriggerGameOver()
    {
        //gameOver = true;
        gameOverCanvas.SetActive(true);
    }

    public void InfiniteMode()
    {
 
        StartCoroutine(DisableCanvasAfterFrame());
    }

    private IEnumerator DisableCanvasAfterFrame()
    {
        // Wait until the end of the frame
        yield return new WaitForEndOfFrame();

        damage = 100f;
        passengers.current = 10;
        gameOverCanvas.SetActive(false);

        // OR if you want to destroy:
        // Destroy(gameOverCanvas);
    }

    public static void RetryScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartMenu");
    }
}

public enum ResourceType
{
    Passengers,
    Coal,
    Food,
    Water,
    Wood,
    Damage         // 0-100 %
}