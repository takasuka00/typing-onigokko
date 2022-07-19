using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;
using System.Threading.Tasks;
using System.Threading;

public class GameScript : MonoBehaviour
{
    public ItemTyping2 item;

    public static bool isPlayerFreezed = false;
    public static int FreezeTime = 3000, FreezeCT = 10000;
    public static int fieldNum = 3;

    public const int NumOfField = 8;

    //ここにfieldの最大個数を入れるよ!!!!!
    public readonly Dictionary<Vect, (int, int)> vectorDictionary = new Dictionary<Vect, (int, int)>
    {
        { Vect.Left, (-1, 0) },
        { Vect.Down, (0, -1) },
        { Vect.Right, (1, 0) },
        { Vect.Up, (0, 1) },
    };

    [HideInInspector] public Vect preVect;

    [HideInInspector] public bool updateFlag;

    public float timeLimitMinute;
    public readonly int interval = 10;
    public readonly int fieldSize = 19;
    public static StgElm operationUnit = StgElm.None;
    [HideInInspector] [SerializeField] private int minute;
    [HideInInspector] [SerializeField] private float seconds;
    private float _oldSeconds;
    public TextMeshProUGUI timerText;
    [HideInInspector] public bool isTeleCommunicatorBreakFlag = true;

    [HideInInspector] public int playerI;
    [HideInInspector] public int playerJ;
    [HideInInspector] public int playerRotation;
    [SerializeField] public GameObject startScreen;
    [SerializeField] public GameObject finishScreen;
    [SerializeField] public GameObject orgaWinField;
    [SerializeField] public GameObject orgaLoseField;
    [SerializeField] public GameObject fugitiveWinField;
    [SerializeField] public GameObject fugitiveLoseField;
    [SerializeField] public GameObject fugitiveField;
    [SerializeField] public GameObject orgaField;
    [SerializeField] public GameObject endFugitiveField;
    [SerializeField] public GameObject endOrgaField;


    readonly List<List<string>> _englishList = new List<List<string>>
    {
        new List<string>
        {
            "act",
            "age",
            "aim",
            "ant",
            "ache",
            "acid",
            "able",
            "again",
            "about",
            "angry",
            "academic",
            "abstraction",
            "achievement"
        },
        new List<string>
        {
            "bad",
            "bee",
            "buy",
            "baby",
            "back",
            "blue",
            "book",
            "busy",
            "basic",
            "blank",
            "bride",
            "bronze",
            "benefit"
        },
        new List<string>
        {
            "cab",
            "cow",
            "cry",
            "city",
            "clap",
            "coin",
            "cold",
            "cube",
            "chair",
            "carry",
            "class",
            "cattle",
            "choose"
        },
        new List<string>
        {
            "die",
            "due",
            "dye",
            "deep",
            "door",
            "duck",
            "devil",
            "drink",
            "death",
            "decide",
            "danger",
            "dailect",
            "deadline"
        },
        new List<string>
        {
            "ear",
            "eat",
            "eye",
            "edit",
            "easy",
            "emit",
            "exit",
            "elite",
            "enjoy",
            "extra",
            "escape",
            "economy",
            "education"
        },
        new List<string>
        {
            "far",
            "few",
            "fix",
            "fare",
            "free",
            "fine",
            "flat",
            "first",
            "flame",
            "focus",
            "famouse"
        },
        new List<string>
        {
            "go",
            "get",
            "guy",
            "gain",
            "gift",
            "glad",
            "good",
            "globe",
            "greed",
            "ground",
            "gently"
        },
        new List<string>
        {
            "hug",
            "hut",
            "home",
            "hide",
            "half",
            "haste",
            "habit",
            "house",
            "human",
            "health",
            "happiness"
        },
        new List<string>
        {
            "ill",
            "idea",
            "iron",
            "item",
            "idea",
            "issue",
            "impact",
            "ignore",
            "island"
        },
        new List<string>
        {
            "jam",
            "jaw",
            "joy",
            "job",
            "join",
            "just",
            "judge",
            "joint",
            "jewel",
            "joyful",
            "junior",
            "jealous",
            "justice"
        },
        new List<string> { "key", "kin", "keep", "know", "kind", "kneel", "kindergarten" },
        new List<string>
        {
            "lag",
            "lap",
            "law",
            "leg",
            "low",
            "late",
            "like",
            "later",
            "light",
            "loose",
            "lunch",
            "little",
            "launch"
        },
        new List<string>
        {
            "mad",
            "mob",
            "mud",
            "make",
            "melt",
            "move",
            "myth",
            "major",
            "month",
            "music",
            "marvel",
            "master",
            "machine"
        },
        new List<string>
        {
            "nap",
            "net",
            "new",
            "neat",
            "nose",
            "note",
            "never",
            "noise",
            "novel",
            "normal",
            "notice",
            "narrow",
            "necessary"
        },
        new List<string>
        {
            "odd",
            "owe",
            "owl",
            "only",
            "oral",
            "ocean",
            "offer",
            "order",
            "obtain",
            "output",
            "octopus",
            "offense",
            "objection"
        },
        new List<string>
        {
            "pay",
            "put",
            "pass",
            "path",
            "pose",
            "peace",
            "phase",
            "pilot",
            "place",
            "people",
            "phrase",
            "poetry",
            "public"
        },
        new List<string> { "quote", "quiet", "quote", "quick", "queen", "question" },
        new List<string>
        {
            "raw",
            "rob",
            "row",
            "race",
            "real",
            "rice",
            "rock",
            "rule",
            "reach",
            "rhyme",
            "radius",
            "reason",
            "rainbow"
        },
        new List<string>
        {
            "sad",
            "saw",
            "shy",
            "sky",
            "son",
            "safe",
            "ship",
            "slow",
            "shade",
            "sight",
            "slave",
            "season",
            "school"
        },
        new List<string>
        {
            "tax",
            "tie",
            "try",
            "task",
            "tear",
            "throw",
            "tired",
            "trace",
            "trend",
            "target",
            "travel",
            "turkey",
            "thermometer"
        },
        new List<string> { "use", "ugly", "unity", "uncle", "upset", "update", "unique" },
        new List<string>
        {
            "vie",
            "vow",
            "very",
            "vote",
            "view",
            "voice",
            "visit",
            "vanish",
            "voyage",
            "variale",
            "vegetable"
        },
        new List<string>
        {
            "war",
            "way",
            "web",
            "win",
            "walk",
            "wide",
            "waste",
            "water",
            "wallet",
            "window",
            "weight"
        },
        new List<string> { "yet", "yard", "yell", "young", "youth", "yellow", "yesterday" },
        new List<string> { "zoom", "zeal", "zero", "zone", "zebra" }
    };

    public Dictionary<Vect, string> WordList = new Dictionary<Vect, string>()
    {
        { Vect.Up, " " },
        { Vect.Down, " " },
        { Vect.Right, " " },
        { Vect.Left, " " },
    };

    private Vect _nowVect = Vect.None;
    private GameStatus _gameStatus;

    public GameStatus gameStatus
    {
        get => _gameStatus;
        set
        {
            _gameStatus = value;
            if (value == GameStatus.FugitiveWin || value == GameStatus.OrgaWin)
            {
                Debug.Log("you are " + ControllerConnecting.tc.part + "and  opponent name is " +
                          TeleCommunicator.opponent);
                GameFinish();
            }
        }
    }

    static List<Vect> SelectVect(Vect vector)
    {
        List<Vect> Vector = new List<Vect> { Vect.Up, Vect.Right, Vect.Down, Vect.Left };
        Vector.Remove(vector);
        return Vector;
    }

    //ここの末尾にfieldを追加していくよ!!!!!
    public readonly StgElm[,,] fieldList = new StgElm[NumOfField, 19, 19]
    {
        {
            {StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block },
            {StgElm.Block, StgElm.Fugitive, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.None, StgElm.None, StgElm.Block },
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.Block,StgElm.Block, StgElm.None, StgElm.Exit},
            {StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None,StgElm.Block,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None,StgElm.None,StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None,StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.Block,StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.Block,StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None,StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.Block,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None,StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.None,StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.Block, StgElm.Orga, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.None,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None,StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None,StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.Block, StgElm.None,StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block,StgElm.None,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block,StgElm.None,StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.Block,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None,StgElm.None, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None,StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.None,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.Block,StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Exit, StgElm.Block, StgElm.Block, StgElm.Block
            }
        },
        {
            {StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.Fugitive, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Exit},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None,StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.Orga, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block,StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block, StgElm.None,StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block, StgElm.None, StgElm.None,StgElm.None, StgElm.Block, StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.Block,StgElm.None, StgElm.Block, StgElm.None, StgElm.Block, StgElm.Block},
            {StgElm.Block, StgElm.None, StgElm.Block, StgElm.None, StgElm.None, StgElm.None, StgElm.Block,StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None, StgElm.None,StgElm.None, StgElm.None, StgElm.None, StgElm.Block},
            {StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block, StgElm.Block,StgElm.Block, StgElm.Exit, StgElm.Block, StgElm.Block, StgElm.Block
            }
        },
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Orga,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Exit,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Fugitive,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Orga,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Exit,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Fugitive,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Fugitive,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Exit,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Orga,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Fugitive,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Exit,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Orga,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Orga,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Exit,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Fugitive,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
        {
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Exit,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Orga,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.Block,StgElm.None,StgElm.Exit,},
{StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Fugitive,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,StgElm.None,StgElm.None,StgElm.None,StgElm.Block,},
{StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,StgElm.Block,},
},
    };


    [SerializeField] TextMeshProUGUI myname;
    [SerializeField] TextMeshProUGUI enemyName;

    void Start()
    {
        gameStatus = GameStatus.Preparation;
        Debug.Log("this is " + operationUnit);
        startScreen.SetActive(true);
        var operationFugitive = operationUnit == StgElm.Fugitive;
        orgaField.SetActive(!operationFugitive);
        fugitiveField.SetActive(operationFugitive);
        item = new ItemTyping2();
        selectEnglish(' ');
        updateFlag = false;

        minute = (int)timeLimitMinute;
        seconds = (timeLimitMinute - minute) * 60;
        _oldSeconds = 0f;
        GameObject cube = (GameObject)Resources.Load("Cube");
        GameObject exit = (GameObject)Resources.Load("CubeExit");
        GameObject clearCube = (GameObject)Resources.Load("ClearCube");

        for (int i = 0; i < 19; i++)
        {
            for (int j = 0; j < 19; j++)
            {
                switch (fieldList[fieldNum, i, j])
                {
                    case StgElm.Block:
                        Instantiate(cube, new Vector3(i * interval - 90, 5.0f, j * interval - 90), Quaternion.identity);
                        break;
                    case StgElm.None:
                        break;
                    case StgElm.Fugitive:
                        if (operationUnit == StgElm.Fugitive)
                        {
                            playerI = i;
                            playerJ = j;
                        }

                        break;
                    case StgElm.Orga:
                        if (operationUnit == StgElm.Orga)
                        {
                            playerI = i;
                            playerJ = j;
                        }

                        break;
                    case StgElm.Exit:
                        Instantiate(exit, new Vector3(i * interval - 90, 5.0f, j * interval - 90), Quaternion.identity);
                        break;
                }

                if (fieldList[fieldNum, i, j] != StgElm.Block)
                {
                    Instantiate(clearCube, new Vector3(i * interval - 90, 5.0f, j * interval - 90),
                        Quaternion.identity);
                }
            }
        }

        Invoke(nameof(StartScreenClose), 2f);
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            string keyString = Input.inputString;
            if (keyString.Length != 0)
            {
//                Debug.Log("gameScript" + keyString);
                char c = keyString[0];
                if (isCapital(c))
                {
                    if (operationUnit == StgElm.Orga)
                    {
                        item.fillItemString(c);
                    }
                }
                else if (isPlayerFreezed)
                {
                    Debug.Log("in Update " + isPlayerFreezed);
                }
                else
                {
                    updateFlag = MovePlayer(selectEnglish(c));
                }
            }
        }

        try
        {
            TimeUpdate(Time.deltaTime);
            if ((int)seconds != (int)_oldSeconds)
            {
                timerText.text = minute.ToString("00") + ":" + ((int)seconds).ToString("00");
            }

            _oldSeconds = seconds;
        }
        catch
        {
            // ignored
        }
    }

    Vect selectEnglish(char i)
    {
        List<Vect> vector = new List<Vect> { Vect.Up, Vect.Right, Vect.Down, Vect.Left };

        // 初期状態の時
        if (_nowVect == Vect.None)
        {
            // 頭文字が被らないようにランダムで単語設定
            for (int a = 0; a < 4; a++)
            {
                // 初めに一度抽選
                int n = _englishList.Count;
                int j = Random.Range(0, n);
                int m = _englishList[j].Count;
                int k = Random.Range(0, m);

                WordList[vector[a]] = _englishList[j][k];

                List<Vect> SelectedVector = SelectVect(vector[a]);

                // 被っていたら再抽選
                while (
                    WordList[vector[a]][0] == WordList[SelectedVector[0]][0]
                    | WordList[vector[a]][0] == WordList[SelectedVector[1]][0]
                    | WordList[vector[a]][0] == WordList[SelectedVector[2]][0]
                )
                {
                    j = Random.Range(0, n);
                    m = _englishList[j].Count;
                    k = Random.Range(0, m);

                    WordList[vector[a]] = _englishList[j][k];
                }
            }

            //  仮でRightに設定
            _nowVect = Vect.Right;
            return _nowVect;
        }

        // それ以外の時
        for (int a = 0; a < 4; a++)
        {
            if (WordList[vector[a]][0] == i)
            {
                // 確かめている方向以外の方向をリストに
                List<Vect> SelectedVector = SelectVect(vector[a]);

                // 始めの一文字消す
                WordList[vector[a]] = WordList[vector[a]].Remove(0, 1);

                // もし単語が打ち終わったら
                if (WordList[vector[a]] == "")
                {
                    // 初めに一度抽選
                    int n = _englishList.Count;
                    int j = Random.Range(0, n);
                    int m = _englishList[j].Count;
                    int k = Random.Range(0, m);

                    WordList[vector[a]] = _englishList[j][k];

                    // 被っていたら再抽選
                    while (
                        WordList[vector[a]][0] == WordList[SelectedVector[0]][0]
                        | WordList[vector[a]][0] == WordList[SelectedVector[1]][0]
                        | WordList[vector[a]][0] == WordList[SelectedVector[2]][0]
                    )
                    {
                        j = Random.Range(0, n);
                        m = _englishList[j].Count;
                        k = Random.Range(0, m);

                        WordList[vector[a]] = _englishList[j][k];
                    }
                }
                else
                {
                    // 前回と違う方向に進むとき
                    if (_nowVect != vector[a])
                    {
                        // 前回の方向以外をリストに
                        List<Vect> SelectedNowVector = SelectVect(_nowVect);

                        // 一度抽選
                        int n = _englishList.Count;
                        int j = Random.Range(0, n);
                        int m = _englishList[j].Count;
                        int k = Random.Range(0, m);

                        WordList[_nowVect] = _englishList[j][k];

                        // 前回進んだ方向の単語を被ってたら再抽選
                        while (
                            WordList[_nowVect][0] == WordList[SelectedNowVector[0]][0]
                            | WordList[_nowVect][0] == WordList[SelectedNowVector[1]][0]
                            | WordList[_nowVect][0] == WordList[SelectedNowVector[2]][0]
                        )
                        {
                            j = Random.Range(0, n);
                            m = _englishList[j].Count;
                            k = Random.Range(0, m);

                            WordList[_nowVect] = _englishList[j][k];
                        }
                    }

                    // 一文字消した後、他の単語の一文字目と被っていたら
                    for (int b = 0; b < 3; b++)
                    {
                        if (WordList[vector[a]][0] == WordList[SelectedVector[b]][0])
                        {
                            // 確かめている方向以外をリストに
                            List<Vect> SVector = SelectVect(vector[b]);
                            List<int> list = new List<int>
                            {
                                WordList[SVector[0]][0],
                                WordList[SVector[1]][0],
                                WordList[SVector[2]][0],
                            };
                            list.Sort();
                            int num = Random.Range(0, _englishList.Count - 3);
                            foreach (var n in list)
                                if (n <= num)
                                    num++;
                            int m = _englishList[num].Count;
                            int k = Random.Range(0, m);
                            WordList[SelectedVector[b]] = _englishList[num][k];
                        }
                    }
                }


                _nowVect = vector[a];

                return _nowVect;
            }
        }

        return Vect.None;
    }

    public void RecoverFreeze()
    {
        Task.Run(() =>
        {
            Thread.Sleep(GameScript.FreezeTime);
            isPlayerFreezed = false;
        });
    }

    void TimeUpdate(float deltaTime)
    {
        if (gameStatus != GameStatus.Play)
            return;
        seconds -= deltaTime;
        if (seconds < 0f)
        {
            if (minute == 0)
                gameStatus = GameStatus.OrgaWin;
            else
            {
                minute--;
                seconds += 60;
            }
        }
    }

    void StartScreenClose()
    {
        Destroy(startScreen);
        gameStatus = GameStatus.Play;
    }

    void GameFinish()
    {
        finishScreen.SetActive(true);
        var isFugitive = operationUnit == StgElm.Fugitive;
        var winStatus = gameStatus == GameStatus.FugitiveWin && operationUnit == StgElm.Fugitive ||
                        gameStatus == GameStatus.OrgaWin && operationUnit == StgElm.Orga;
        endOrgaField.SetActive(!isFugitive);
        endFugitiveField.SetActive(isFugitive);
        fugitiveWinField.SetActive(winStatus && isFugitive);
        fugitiveLoseField.SetActive(!winStatus && isFugitive);
        orgaWinField.SetActive(winStatus && !isFugitive);
        orgaLoseField.SetActive(!winStatus && !isFugitive);
    }

    char GetKey()
    {
        if (Input.anyKeyDown)
        {
            string keyString = Input.inputString;
            char i = keyString[0];
            return i;
        }

        return ' ';
    }

    bool MovePlayer(Vect vect)
    {
        switch (vect)
        {
            case Vect.Left:
                playerRotation = 3;
                break;
            case Vect.Down:
                playerRotation = 2;
                break;
            case Vect.Right:
                playerRotation = 1;
                break;
            case Vect.Up:
                playerRotation = 0;
                break;
            default:
                return false;
        }

        playerI += vectorDictionary[vect].Item1;
        playerJ += vectorDictionary[vect].Item2;
        if (playerI < 0)
            playerI = 0;
        if (playerJ < 0)
            playerJ = 0;
        if (playerI >= fieldSize)
            playerI = fieldSize - 1;
        if (playerJ >= fieldSize)
            playerJ = fieldSize - 1;
        if (fieldList[fieldNum, playerI, playerJ] == StgElm.Block)
        {
            playerI -= vectorDictionary[vect].Item1;
            playerJ -= vectorDictionary[vect].Item2;
        }

        ControllerConnecting.tc.Write(playerI + "," + playerJ + ","); //逆かも？


        return true;
    }

    private void OnDestroy()
    {
        isTeleCommunicatorBreakFlag = false;
    }

    private bool isCapital(char c)
    {
        if ('A' <= c && c <= 'Z') return true;
        else return false;
    }

    private void OnApplicationQuit()
    {
        isTeleCommunicatorBreakFlag = false;
    }
}

public enum Vect
{
    None,
    Up,
    Right,
    Down,
    Left
}

public enum StgElm
{
    Block,
    None,
    Fugitive,
    Orga,
    Exit
}

public enum GameStatus
{
    Preparation,
    Play,
    FugitiveWin,
    OrgaWin,
}