using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Arabicopoly
{
    /// <summary>
    /// Playable greybox prototype: 28-tile board, 1-4 local hot-seat players,
    /// dice, movement, question popup, rewards and local save.
    /// Replace IMGUI with polished Canvas UI in the visual-production phase.
    /// </summary>
    public class ArabicopolyPrototype : MonoBehaviour
    {
        [Header("Prototype setup")]
        [Range(1, 4)] public int playerCount = 2;
        [Range(7, 9)] public int grade = 7;
        public float tileSpacing = 2.0f;
        public float moveSpeed = 5f;

        private readonly List<Transform> waypoints = new List<Transform>();
        private readonly List<Transform> tokens = new List<Transform>();
        private readonly List<PlayerData> players = new List<PlayerData>();

        private QuestionDatabase database;
        private int activePlayer;
        private bool busy;
        private bool questionOpen;
        private QuestionData currentQuestion;
        private string feedback = "Tekan ROLL DICE untuk memulai.";
        private int lastDice;
        private int selectedAnswer = -1;
        private bool gameStarted;

        private readonly string[] categories =
        {
            "mufradat", "qawaid", "qiraah", "hiwar"
        };

        private void Start()
        {
            database = GetComponent<QuestionDatabase>();
            if (database == null) database = gameObject.AddComponent<QuestionDatabase>();

            BuildBoard();
            CreatePlayers();
            gameStarted = true;
        }

        private void BuildBoard()
        {
            // Square perimeter: 8 tiles per side, with corners shared only once.
            List<Vector3> positions = new List<Vector3>();
            float half = 3.5f * tileSpacing;

            for (int i = 0; i < 8; i++)
                positions.Add(new Vector3(-half + i * tileSpacing, 0.25f, -half));
            for (int i = 1; i < 8; i++)
                positions.Add(new Vector3(half, 0.25f, -half + i * tileSpacing));
            for (int i = 1; i < 8; i++)
                positions.Add(new Vector3(half - i * tileSpacing, 0.25f, half));
            for (int i = 1; i < 7; i++)
                positions.Add(new Vector3(-half, 0.25f, half - i * tileSpacing));

            for (int i = 0; i < positions.Count; i++)
            {
                GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tile.name = "Tile_" + i.ToString("00");
                tile.transform.position = positions[i];
                tile.transform.localScale = new Vector3(1.75f, 0.35f, 1.75f);
                tile.transform.SetParent(transform);

                Renderer renderer = tile.GetComponent<Renderer>();
                renderer.material.color = TileColor(i);

                GameObject marker = new GameObject("Waypoint_" + i.ToString("00"));
                marker.transform.position = positions[i] + Vector3.up * 0.5f;
                marker.transform.SetParent(transform);
                waypoints.Add(marker.transform);
            }

            GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cube);
            center.name = "Central_Arabian_City_Greybox";
            center.transform.position = new Vector3(0, 0.5f, 0);
            center.transform.localScale = new Vector3(7.0f, 1.0f, 7.0f);
            center.transform.SetParent(transform);
            center.GetComponent<Renderer>().material.color = new Color(0.72f, 0.58f, 0.36f);
        }

        private Color TileColor(int index)
        {
            if (index == 0) return new Color(0.95f, 0.72f, 0.20f);
            switch (index % 4)
            {
                case 0: return new Color(0.28f, 0.65f, 0.40f);
                case 1: return new Color(0.30f, 0.48f, 0.78f);
                case 2: return new Color(0.55f, 0.40f, 0.72f);
                default: return new Color(0.90f, 0.53f, 0.25f);
            }
        }

        private void CreatePlayers()
        {
            players.Clear();
            tokens.Clear();

            Color[] colors = { Color.red, Color.blue, Color.green, Color.yellow };
            for (int i = 0; i < playerCount; i++)
            {
                players.Add(new PlayerData("Pemain " + (i + 1)));

                GameObject token = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                token.name = "PlayerToken_" + (i + 1);
                token.transform.localScale = new Vector3(0.55f, 0.75f, 0.55f);
                token.transform.position = waypoints[0].position + new Vector3((i - 1.5f) * 0.35f, 0.8f, 0);
                token.GetComponent<Renderer>().material.color = colors[i];
                tokens.Add(token.transform);
            }
        }

        public void RollDice()
        {
            if (busy || questionOpen || !gameStarted) return;
            lastDice = Random.Range(1, 7);
            feedback = players[activePlayer].playerName + " mendapat angka " + lastDice + ".";
            StartCoroutine(MoveCurrentPlayer(lastDice));
        }

        private IEnumerator MoveCurrentPlayer(int steps)
        {
            busy = true;
            PlayerData player = players[activePlayer];

            for (int i = 0; i < steps; i++)
            {
                player.boardPosition = (player.boardPosition + 1) % waypoints.Count;
                Vector3 target = waypoints[player.boardPosition].position + Vector3.up * 0.85f;
                Transform token = tokens[activePlayer];

                while (Vector3.Distance(token.position, target) > 0.04f)
                {
                    token.position = Vector3.MoveTowards(
                        token.position, target, moveSpeed * Time.deltaTime);
                    yield return null;
                }
                yield return new WaitForSeconds(0.08f);
            }

            busy = false;
            OpenQuestionForCurrentTile();
        }

        private void OpenQuestionForCurrentTile()
        {
            int tile = players[activePlayer].boardPosition;
            string category = categories[tile % categories.Length];
            currentQuestion = database != null
                ? database.GetRandomQuestion(grade, category)
                : null;

            if (currentQuestion == null)
            {
                feedback = "Belum ada soal untuk kategori " + category + " kelas " + grade + ".";
                EndTurn();
                return;
            }

            questionOpen = true;
            selectedAnswer = -1;
            feedback = "Pilih jawaban yang paling tepat.";
        }

        private void SubmitAnswer(int answer)
        {
            if (!questionOpen || currentQuestion == null) return;

            PlayerData player = players[activePlayer];
            selectedAnswer = answer;

            if (answer == currentQuestion.correctAnswer)
            {
                player.correctAnswers++;
                player.coins += currentQuestion.rewardCoin;
                player.xp += currentQuestion.rewardXP;
                feedback = "BENAR! " + currentQuestion.explanation;
            }
            else
            {
                player.wrongAnswers++;
                feedback = "Belum tepat. " + currentQuestion.explanation;
            }

            questionOpen = false;
            currentQuestion = null;
            SaveProgress();
        }

        private void EndTurn()
        {
            if (players.Count > 0)
            {
                activePlayer = (activePlayer + 1) % players.Count;
                SaveProgress();
            }
        }

        private void SaveProgress()
        {
            LocalSaveData save = new LocalSaveData
            {
                grade = grade,
                activePlayerIndex = activePlayer,
                players = players.ToArray()
            };
            LocalSaveManager.Save(save);
        }

        private void OnGUI()
        {
            GUI.skin.button.fontSize = 18;
            GUI.skin.label.fontSize = 18;
            GUI.skin.box.fontSize = 18;

            GUI.Box(new Rect(12, 12, 330, 115), "ARABICOPOLY • PROTOTYPE");
            GUI.Label(new Rect(28, 48, 300, 28), "Kelas: " + grade + "  |  Pemain: " + playerCount);
            if (players.Count > 0)
            {
                PlayerData p = players[activePlayer];
                GUI.Label(new Rect(28, 78, 300, 28),
                    p.playerName + "  •  " + p.coins + " koin  •  " + p.xp + " XP");
            }

            GUI.Box(new Rect(12, 138, 330, 92), feedback);

            if (!questionOpen)
            {
                GUI.enabled = !busy;
                if (GUI.Button(new Rect(20, 245, 150, 55), "ROLL DICE"))
                    RollDice();

                if (GUI.Button(new Rect(185, 245, 150, 55), "NEXT TURN"))
                    EndTurn();

                GUI.enabled = true;
            }
            else if (currentQuestion != null)
            {
                float panelY = Screen.height - 330;
                GUI.Box(new Rect(12, panelY, Screen.width - 24, 310),
                    currentQuestion.category.ToUpperInvariant() + " • " + currentQuestion.difficulty);

                GUI.Label(new Rect(30, panelY + 45, Screen.width - 60, 55),
                    currentQuestion.question);

                string[] opts = currentQuestion.options ?? new string[0];
                for (int i = 0; i < opts.Length && i < 4; i++)
                {
                    float x = 25 + (i % 2) * ((Screen.width - 60) / 2);
                    float y = panelY + 110 + (i / 2) * 70;
                    if (GUI.Button(new Rect(x, y, (Screen.width - 70) / 2, 55),
                        opts[i]))
                        SubmitAnswer(i);
                }
            }

            float listY = 320;
            GUI.Box(new Rect(12, listY, 330, 180), "STATUS PEMAIN");
            for (int i = 0; i < players.Count; i++)
            {
                PlayerData p = players[i];
                GUI.Label(new Rect(28, listY + 35 + i * 32, 300, 28),
                    p.playerName + ": " + p.coins + " koin | " +
                    p.correctAnswers + " benar");
            }

            GUI.Label(new Rect(12, Screen.height - 30, Screen.width - 24, 24),
                "Prototype greybox • UI final dan aset 3D akan dibuat pada tahap berikutnya.");
        }
    }
}
