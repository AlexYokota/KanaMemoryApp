using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;




public class GameController : MonoBehaviour
{
    [SerializeField]
    private Sprite bgimage;

    public Sprite[] cards;
    public Sprite[] cards2;

    private List<int> taken = new List<int>();

    public List<Sprite> gameCards = new List<Sprite>();
    
    public List<Button> btns = new List<Button>();

    private bool firstguess, secondguess;

    private int countguess;
    private int countcorrectguesses;
    private int gameguesses;
    private int firstguessindex, secondguessindex;

    private string firstguesscard, secondguesscard;

    public Text cg, hs, finish,newhigh;
    public GameObject win;

    private void Awake()
    {
        MobileAds.Initialize(InitializationStatus => { });
        cards = Resources.LoadAll<Sprite>("Sprites/"+PlayerPrefs.GetString("Type1"));
        cards2 = Resources.LoadAll<Sprite>("Sprites/" + PlayerPrefs.GetString("Type2"));
        if (PlayerPrefs.GetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2")) == 0) { PlayerPrefs.SetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty")+PlayerPrefs.GetString("Type1")+PlayerPrefs.GetString("Type2"), 999999); }
        hs.text = PlayerPrefs.GetInt("HighScore"+PlayerPrefs.GetFloat("Difficulty")+PlayerPrefs.GetString("Type1")+PlayerPrefs.GetString("Type2")).ToString();
    }

    private void Start()
    {
        
        GetButtons();
        AddListeners();
        AddGameCards();
        Shuffle(gameCards);
        gameguesses = gameCards.Count / 2;
    }

    void AddGameCards()
    {
        int looper = btns.Count;
        int index = 0;
        int fulldeck = 0;

        for (int i = 0; fulldeck < looper/2; i++)
        {
            index = Random.Range(0, cards.Length);
            
            if (!taken.Contains(index)){
                gameCards.Add(cards[index]);
                gameCards.Add(cards2[index]);
                taken.Add(index);
                fulldeck++;
            }
            
        }
    }

    void AddListeners()
    {
        foreach(Button btn in btns)
        {
            btn.onClick.AddListener(()=> PickACard());
        }
    }

    void GetButtons()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("memorybutton");
        for (int i = 0; i < objects.Length; i++)
        {
            btns.Add(objects[i].GetComponent<Button>());
            btns[i].image.sprite = bgimage;

        }

    }

    public void PickACard()
    {
        string name = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name;
        
        if (!firstguess)
        {
            firstguess = true;
            firstguessindex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);
            firstguesscard = gameCards[firstguessindex].name.Substring(gameCards[firstguessindex].name.Length - 2);
            btns[firstguessindex].image.sprite = gameCards[firstguessindex];
            btns[firstguessindex].enabled = false;
        }

        else if (!secondguess)
        {
            secondguess = true;
            secondguessindex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);
            secondguesscard = gameCards[secondguessindex].name.Substring(gameCards[secondguessindex].name.Length - 2);
            btns[secondguessindex].image.sprite = gameCards[secondguessindex];
            StartCoroutine(CheckIfCardsMatch());
            countguess++;
            cg.text = countguess.ToString();
            
        }

        IEnumerator CheckIfCardsMatch()
        {
            yield return new WaitForSeconds(1f);

            if (firstguesscard == secondguesscard)
            {
                yield return new WaitForSeconds(0.5f);
                btns[firstguessindex].interactable = false;
                btns[secondguessindex].interactable = false;
                btns[firstguessindex].image.color = new Color(0, 0, 0, 0);
                btns[secondguessindex].image.color = new Color(0, 0, 0, 0);
                CheckifGameHasFinished();
            }
            else
            {
                yield return new WaitForSeconds(0.5f);
                btns[firstguessindex].image.sprite=bgimage;
                btns[secondguessindex].image.sprite = bgimage;
                btns[firstguessindex].enabled = true;
            }
            
            firstguess = secondguess = false;
        }

        void CheckifGameHasFinished()
        {
            countcorrectguesses++;
            if (countcorrectguesses == gameguesses)
            {
                newhigh.text = "";
                if (countguess < PlayerPrefs.GetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2")))
                {
                    PlayerPrefs.SetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2"), countguess);
                    newhigh.text = "New Highscore!";
                }
                hs.text = PlayerPrefs.GetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2")).ToString();
                finish.text = "You finished after "+countguess+ " guesses!";
                win.SetActive(true);

            }
           
        }
    }

    void Shuffle(List<Sprite> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Sprite temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void ResetHighScore()
    {
        PlayerPrefs.SetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2"), 999999);
        hs.text = PlayerPrefs.GetInt("HighScore" + PlayerPrefs.GetFloat("Difficulty") + PlayerPrefs.GetString("Type1") + PlayerPrefs.GetString("Type2")).ToString();
    }

    public void backtomenu()
    {
        SceneManager.LoadScene(0);
    }

    public void restart()
    {
        SceneManager.LoadScene(1);
    }
}
