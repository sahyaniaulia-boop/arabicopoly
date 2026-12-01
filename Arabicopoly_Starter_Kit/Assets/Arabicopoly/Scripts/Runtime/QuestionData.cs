using System;
using System.Collections.Generic;

namespace Arabicopoly
{
    [Serializable]
    public class QuestionData
    {
        public string id;
        public int grade;
        public string category;
        public string topic;
        public string difficulty;
        public string questionType;
        public string question;
        public string instruction;
        public string[] options;
        public int correctAnswer;
        public string explanation;
        public int rewardXP;
        public int rewardCoin;
        public string audioKey;
    }

    [Serializable]
    public class QuestionCollection
    {
        public List<QuestionData> questions = new List<QuestionData>();
    }
}
