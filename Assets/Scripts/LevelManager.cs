using UnityEngine;
using UnityEngine.UI;

// Runs one level: spawns asteroids and heretics (Practical 4), places the relic,
// opens the warp once the relic is taken, triggers holy malfunctions and updates the HUD.
// The player can bless the crew (E or right click) to end a malfunction early, but then
// has to wait for the blessing to recharge, so it's a choice: use it now or save it.
public class LevelManager : MonoBehaviour
{
    public GameObject[] asteroidPrefabs;
    public GameObject hereticPrefab;
    public GameObject bossPrefab;
    public GameObject relicPrefab;
    public GameObject warp;

    public int howManyAsteroids = 6;
    public int howManyHeretics = 0;
    public float malfunctionEvery = 15f;
    public float malfunctionLength = 5f;
    public string levelName = "System I";
    public float blessCooldown = 20f;

    // HUD
    public Image[] faithIcons;
    public Image[] relicIcons;
    public Sprite faithFull, faithEmpty, relicFull, relicEmpty;
    public Text scoreText;
    public GameObject alertPanel;
    public Text alertText;
    public Image alertPortrait;
    public Sprite navigatorFace, gunnerFace, engineerFace;
    public Text blessText;

    private MoveShip ship;
    private float nextMalfunction;
    private float alertEnds;
    private float blessReadyAt;
    private bool malfunctionOn;

    void Start()
    {
        ship = GameObject.FindGameObjectWithTag("Player").GetComponent<MoveShip>();
        warp.SetActive(false);

        for (int i = 0; i < howManyAsteroids; i++)
        {
            GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
            GameObject tmpAsteroid = Instantiate(prefab, RandomSpotAwayFromShip(), Quaternion.Euler(0, 0, Random.Range(0, 360)));
            tmpAsteroid.transform.localScale *= Random.Range(0.8f, 1.3f);
            AsteroidMove am = tmpAsteroid.GetComponent<AsteroidMove>();
            am.mx = Random.Range(-60, 60);
            am.my = Random.Range(-60, 60);
            am.rotz = Random.Range(-12, 12);
        }

        for (int i = 0; i < howManyHeretics; i++)
        {
            Instantiate(hereticPrefab, RandomSpotAwayFromShip(), Quaternion.identity);
        }

        // on level 3 the Arch-Heretic guards the relic
        Vector3 relicSpot = RandomSpotAwayFromShip();
        Instantiate(relicPrefab, relicSpot, Quaternion.identity);
        string goal = "\nFind the relic!";
        if (bossPrefab != null)
        {
            Instantiate(bossPrefab, relicSpot + new Vector3(0f, 1.5f, 0f), Quaternion.identity);
            goal = "\nThe Arch-Heretic guards the relic!";
        }

        nextMalfunction = Time.time + malfunctionEvery;
        blessReadyAt = Time.time;
        ShowAlert(levelName + goal, 3f, null);
    }

    void Update()
    {
        if (Time.time > nextMalfunction)
        {
            StartMalfunction();
        }
        if (Time.time > alertEnds && alertPanel.activeSelf)
        {
            EndMalfunction();
        }

        bool blessReady = Time.time >= blessReadyAt;
        if (malfunctionOn && blessReady && !PauseMenu.paused && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(1)))
        {
            EndMalfunction();
            blessReadyAt = Time.time + blessCooldown;
            blessReady = false;
            GameState.instance.PlaySound(GameState.instance.pickupSound);
            ShowAlert("Blessed! The crew gets back to work", 1.5f, null);
        }
        if (blessReady)
        {
            // blink while there is something to bless
            bool blink = malfunctionOn && Mathf.FloorToInt(Time.time * 4) % 2 == 0;
            blessText.text = "E / RIGHT CLICK   BLESS THE CREW";
            blessText.color = blink ? Color.white : new Color(1f, 0.82f, 0.36f);
        }
        else
        {
            blessText.text = "BLESSING RECHARGES  " + Mathf.CeilToInt(blessReadyAt - Time.time);
            blessText.color = new Color(1f, 1f, 1f, 0.4f);
        }

        GameState gs = GameState.instance;
        for (int i = 0; i < faithIcons.Length; i++)
        {
            faithIcons[i].sprite = i < gs.faith ? faithFull : faithEmpty;
        }
        for (int i = 0; i < relicIcons.Length; i++)
        {
            relicIcons[i].sprite = i < gs.relics ? relicFull : relicEmpty;
        }
        scoreText.text = gs.score.ToString("00000");
    }

    public void OpenWarp()
    {
        warp.SetActive(true);
        EndMalfunction();
        ShowAlert("Relic secured!\nFly into the warp", 3f, null);
    }

    private void ShowAlert(string message, float seconds, Sprite face)
    {
        alertText.text = message;
        alertPortrait.enabled = face != null;
        alertPortrait.sprite = face;
        alertPanel.SetActive(true);
        alertEnds = Time.time + seconds;
    }

    private void StartMalfunction()
    {
        EndMalfunction();
        malfunctionOn = true;
        int pick = Random.Range(0, 3);
        if (pick == 0)
        {
            ship.controlsReversed = true;
            ShowAlert("Brother Navigator is steering backwards!\nCONTROLS REVERSED", malfunctionLength, navigatorFace);
        }
        else if (pick == 1)
        {
            ship.cannonJammed = true;
            ShowAlert("Brother Gunner is polishing the cannon!\nCANNON JAMMED", malfunctionLength, gunnerFace);
        }
        else
        {
            ship.enginePraying = true;
            ShowAlert("Brother Engineer has stopped to pray!\nNO THRUST", malfunctionLength, engineerFace);
        }
        nextMalfunction = Time.time + malfunctionEvery + Random.Range(-3f, 3f);
    }

    private void EndMalfunction()
    {
        ship.controlsReversed = false;
        ship.cannonJammed = false;
        ship.enginePraying = false;
        malfunctionOn = false;
        alertPanel.SetActive(false);
    }

    private Vector3 RandomSpotAwayFromShip()
    {
        Vector3 spot;
        do
        {
            spot = new Vector3(Random.Range(-7.5f, 7.5f), Random.Range(-3.8f, 3.3f), 0f);
        } while (Vector3.Distance(spot, ship.transform.position) < 3f);
        return spot;
    }
}
