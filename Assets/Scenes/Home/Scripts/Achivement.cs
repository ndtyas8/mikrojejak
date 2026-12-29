using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Scene.Home
{
    public class Achivement : MonoBehaviour
    {
        [SerializeField] TMP_Text correctAnswersText;
        [SerializeField] TMP_Text wrongAnswersText;
        [SerializeField] TMP_Text totalPointsText;
        [SerializeField] TMP_Text scoreAchivementText;
        [SerializeField] TMP_Text messageText;
        [SerializeField] TMP_Text titleText;
        [SerializeField] Image titleImage;
        [SerializeField] AchivementContent[] achivementContents;

        public static float maxPoint = 12;

        public enum SceneID
        {
            Anim1, Anim2, Anim3
        }

        static string GetSavePath(SceneID sceneID)
        {
            return Path.Join(Application.persistentDataPath, sceneID.ToString() + ".json");
        }

        public static void SaveData(SceneID sceneID, float correct, float wrong)
        {
            var data = new AchivementJSON
            {
                CorrectAnswer = correct,
                WrongAnswer = wrong,
            };
            var json = JsonUtility.ToJson(data);
            File.WriteAllText(GetSavePath(sceneID), json);
        }

        public static Dictionary<SceneID,AchivementJSON> LoadAllData()
        {
            var container = new Dictionary<SceneID,AchivementJSON>();
            foreach (var item in (SceneID[])Enum.GetValues(typeof(SceneID)))
            {
                var path = GetSavePath(item);
                if (!File.Exists(path)) continue;
                var json = File.ReadAllText(path);
                var data = JsonUtility.FromJson<AchivementJSON>(json);
                container[item] = data;
            }
            return container;
        }

        /// <summary>
        /// Deletes all saved per-scene achievement files so scores reset to 0.
        /// </summary>
        public static void ResetAllData()
        {
            foreach (var item in (SceneID[])Enum.GetValues(typeof(SceneID)))
            {
                var path = GetSavePath(item);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        public void Init()
        {
            var data = LoadAllData();
            var totalCorrect = 0f;
            var totalWrong = 0f;
            foreach (var (key, value) in data)
            {
                totalCorrect += value.CorrectAnswer;
                totalWrong += value.WrongAnswer;
            }
            var points = (totalCorrect * 2) - totalWrong;
            var initTextFormat = "{0}";
            correctAnswersText.SetText(initTextFormat, totalCorrect);
            wrongAnswersText.SetText(initTextFormat, totalWrong);
            totalPointsText.SetText(initTextFormat, points);
            scoreAchivementText.SetText("{0} / {1}", Mathf.Max(0, points), maxPoint);
            BuildContent(points);
        }

        void BuildContent(float point)
        {
            var selected = achivementContents
                .Where(x => point >= x.minPoint)
                .OrderByDescending(x => x.minPoint)
                .FirstOrDefault();
            if (selected == null) return;
            titleText.SetText(selected.titleName);
            titleImage.sprite = selected.titleIcon;
            messageText.SetText(selected.message);
        }

        [Serializable]
        public class AchivementJSON
        {
            public float CorrectAnswer;
            public float WrongAnswer;
        }

        [Serializable]
        class AchivementContent
        {
            public float minPoint;
            public Sprite titleIcon;
            public string titleName;
            [TextArea] public string message;
        }
    }
}