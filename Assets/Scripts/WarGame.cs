using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarGame : MonoBehaviour
{
    // ----- UI hooked up in the Inspector (public = shows as a slot to drag into) -----
    [Header("Card Display")]
    public TextMeshProUGUI playerCardText;   // the big card on my side
    public TextMeshProUGUI aiCardText;       // the big card on the CPU side
    public Image playerCardPanel;            // my card's background (changes color)
    public Image aiCardPanel;                // CPU card's background

    [Header("Stats")]
    public TextMeshProUGUI playerCountText;  // "Your cards: 26"
    public TextMeshProUGUI aiCountText;      // "CPU cards: 26"
    public TextMeshProUGUI roundText;        // "Round: 0"
    public TextMeshProUGUI warsText;         // "Wars: 0"

    [Header("Messages")]
    public TextMeshProUGUI messageText;      // the message in the middle
    public TextMeshProUGUI historyText;      // the log of recent rounds

    [Header("Buttons")]
    public Button drawButton;
    public Button newGameButton;

    [Header("Card Colors")]
    public Color winColor  = new Color(0.15f, 0.50f, 0.15f);  // green
    public Color loseColor = new Color(0.55f, 0.12f, 0.12f);  // red
    public Color warColor  = new Color(0.60f, 0.45f, 0.05f);  // gold
    public Color idleColor = new Color(0.12f, 0.12f, 0.18f);  // face-down

    [Header("Settings")]
    public int   maxHistoryLines = 10;
    public float flipDelay       = 0.35f;    // how long the flip takes

    // ----- The game's memory -----
    // A Queue acts like a real deck: draw from the top (Dequeue), won cards go to the bottom (Enqueue).
    private Queue<Card> playerDeck = new Queue<Card>();
    private Queue<Card> aiDeck     = new Queue<Card>();
    private List<string> history   = new List<string>();
    private int  round;
    private int  wars;
    private bool busy;       // true while a flip is animating, so DRAW can't be spammed
    private bool gameOver;

    // A Card is just two numbers: rank (2-14, Ace = 14) and suit (0-3).
    struct Card
    {
        public int rank;
        public int suit;

        // Turn the rank number into a letter for face cards.
        public string Label() => rank switch { 14 => "A", 13 => "K", 12 => "Q", 11 => "J", _ => rank.ToString() };
        // Turn the suit number into its symbol.
        public string Suit()  => suit switch { 0 => "♠", 1 => "♥", 2 => "♦", _ => "♣" };
        public bool   IsRed() => suit == 1 || suit == 2;   // hearts & diamonds are red

        // Big card for the panel; Small card for the history log. Red text for red suits.
        public string Big()   { string c = IsRed() ? "#FF5555" : "#F0F0F0"; return $"<color={c}><size=72><b>{Label()}</b></size>\n<size=48>{Suit()}</size></color>"; }
        public string Small() { string c = IsRed() ? "#FF5555" : "#F0F0F0"; return $"<color={c}>{Label()}{Suit()}</color>"; }
    }

    // Unity runs this once at the start.
    void Start()
    {
        drawButton.onClick.AddListener(Draw);        // DRAW button runs Draw()
        newGameButton.onClick.AddListener(NewGame);  // NEW GAME button runs NewGame()
        NewGame();
    }

    // Build a fresh deck, shuffle it, and deal it out evenly.
    public void NewGame()
    {
        StopAllCoroutines();
        playerDeck.Clear();
        aiDeck.Clear();
        history.Clear();
        round = 0; wars = 0; busy = false; gameOver = false;

        // Make all 52 cards: 4 suits x 13 ranks.
        List<Card> deck = new List<Card>();
        for (int suit = 0; suit < 4; suit++)
            for (int rank = 2; rank <= 14; rank++)
                deck.Add(new Card { rank = rank, suit = suit });

        // Shuffle: swap each card with a random one.
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }

        // Deal: even positions to me, odd positions to the CPU (so we each get 26).
        for (int i = 0; i < deck.Count; i++)
        {
            if (i % 2 == 0) playerDeck.Enqueue(deck[i]);
            else            aiDeck.Enqueue(deck[i]);
        }

        playerCardPanel.color = idleColor; aiCardPanel.color = idleColor;
        playerCardText.text = "?"; aiCardText.text = "?";
        messageText.text = "Press DRAW to flip!";
        drawButton.interactable = true;
        UpdateStats();
    }

    // Runs when DRAW is clicked.
    void Draw()
    {
        if (busy || gameOver) return;       // ignore clicks mid-flip or after the game ends
        StartCoroutine(PlayRound());        // a coroutine so we can pause between flips
    }

    // Play one round. If the cards tie, it keeps going as a War.
    IEnumerator PlayRound()
    {
        busy = true;
        drawButton.interactable = false;

        List<Card> pot = new List<Card>();          // every card being played for this round
        Card mine = playerDeck.Dequeue();           // my top card
        Card cpu  = aiDeck.Dequeue();               // CPU top card
        pot.Add(mine); pot.Add(cpu);
        round++;

        yield return Reveal(mine, cpu);             // flip them face up

        // Keep doing Wars as long as the two cards are equal.
        while (mine.rank == cpu.rank)
        {
            wars++;
            messageText.text = "⚔  W A R !";
            AddHistory($"<color=#FFD700>⚔ WAR! Round {round}</color>");
            playerCardPanel.color = warColor; aiCardPanel.color = warColor;
            yield return new WaitForSeconds(flipDelay * 1.5f);

            // Each player puts up to 3 cards face down into the pot.
            for (int i = 0; i < 3 && playerDeck.Count > 0 && aiDeck.Count > 0; i++)
            {
                pot.Add(playerDeck.Dequeue());
                pot.Add(aiDeck.Dequeue());
            }

            // If someone can't afford the War, split the pot and stop.
            if (playerDeck.Count == 0 || aiDeck.Count == 0)
            {
                SplitPot(pot);
                messageText.text = "⚔ WAR — not enough cards. Pot split!";
                EndRound();
                yield break;
            }

            // Flip the deciding cards.
            mine = playerDeck.Dequeue();
            cpu  = aiDeck.Dequeue();
            pot.Add(mine); pot.Add(cpu);
            yield return Reveal(mine, cpu);
        }

        // No tie: the higher card wins the whole pot.
        if (mine.rank > cpu.rank)
        {
            foreach (Card c in pot) playerDeck.Enqueue(c);
            messageText.text = $"You win the flip! +{pot.Count} cards";
            AddHistory($"R{round}: {mine.Small()} vs {cpu.Small()} → <color=green>YOU +{pot.Count}</color>");
        }
        else
        {
            foreach (Card c in pot) aiDeck.Enqueue(c);
            messageText.text = $"CPU wins the flip! +{pot.Count} to CPU";
            AddHistory($"R{round}: {mine.Small()} vs {cpu.Small()} → <color=red>CPU +{pot.Count}</color>");
        }

        EndRound();
    }

    // Show both cards face down, pause, then reveal them with win/lose colors.
    IEnumerator Reveal(Card mine, Card cpu)
    {
        playerCardPanel.color = idleColor; aiCardPanel.color = idleColor;
        playerCardText.text = "?"; aiCardText.text = "?";
        messageText.text = "Flipping...";
        yield return new WaitForSeconds(flipDelay);

        // Green if my card is higher, red if lower, gold if equal (a War).
        playerCardPanel.color = mine.rank > cpu.rank ? winColor : mine.rank < cpu.rank ? loseColor : warColor;
        aiCardPanel.color     = cpu.rank > mine.rank ? winColor : cpu.rank < mine.rank ? loseColor : warColor;
        playerCardText.text = mine.Big();
        aiCardText.text     = cpu.Big();
        yield return new WaitForSeconds(flipDelay * 0.6f);
    }

    // Used when a War can't finish: deal the pot back out evenly.
    void SplitPot(List<Card> pot)
    {
        for (int i = 0; i < pot.Count; i++)
        {
            if (i % 2 == 0) playerDeck.Enqueue(pot[i]);
            else            aiDeck.Enqueue(pot[i]);
        }
    }

    // After a round: refresh the numbers, check for a winner, re-enable the button.
    void EndRound()
    {
        UpdateStats();
        if (playerDeck.Count == 0)      { messageText.text = $"CPU WINS!  {round} rounds · {wars} wars"; gameOver = true; }
        else if (aiDeck.Count == 0)     { messageText.text = $"YOU WIN!  {round} rounds · {wars} wars";  gameOver = true; }
        drawButton.interactable = !gameOver;
        busy = false;
    }

    // Keep only the last few lines in the history log.
    void AddHistory(string line)
    {
        history.Add(line);
        if (history.Count > maxHistoryLines) history.RemoveAt(0);
    }

    // Update all the text on screen.
    void UpdateStats()
    {
        playerCountText.text = $"Your cards: {playerDeck.Count}";
        aiCountText.text     = $"CPU cards:  {aiDeck.Count}";
        roundText.text       = $"Round: {round}";
        warsText.text        = $"Wars:  {wars}";
        historyText.text     = string.Join("\n", history);
    }
}
