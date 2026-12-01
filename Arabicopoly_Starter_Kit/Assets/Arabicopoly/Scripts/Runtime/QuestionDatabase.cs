using System.Collections.Generic;
using UnityEngine;

namespace Arabicopoly
{
    public class QuestionDatabase : MonoBehaviour
    {
        [SerializeField] private TextAsset questionJson;
        private List<QuestionData> questions = new List<QuestionData>();

        public IReadOnlyList<QuestionData> AllQuestions => questions;

        private void Awake()
        {
            if (questionJson == null)
                questionJson = Resources.Load<TextAsset>("Questions/questions");

            LoadQuestions();
        }

        public void LoadQuestions()
        {
            if (questionJson == null)
            {
                Debug.LogError("Arabicopoly: questions.json tidak ditemukan di Resources/Questions.");
                questions.Clear();
                return;
            }

            try
            {
                QuestionCollection collection =
                    JsonUtility.FromJson<QuestionCollection>(questionJson.text);

                questions = collection != null && collection.questions != null
                    ? collection.questions
                    : new List<QuestionData>();

                Debug.Log("Arabicopoly: berhasil memuat " + questions.Count + " soal.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Gagal membaca bank soal: " + ex.Message);
                questions.Clear();
            }
        }

        public List<QuestionData> GetQuestions(int grade, string category)
        {
            return questions.FindAll(q =>
                q.grade == grade &&
                q.category.ToLowerInvariant() == category.ToLowerInvariant());
        }

        public QuestionData GetRandomQuestion(int grade, string category)
        {
            List<QuestionData> pool = GetQuestions(grade, category);
            if (pool.Count == 0) return null;
            return pool[Random.Range(0, pool.Count)];
        }
    }
}
