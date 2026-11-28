using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OrbitalFrontier
{
    public sealed class MissionManager : MonoBehaviour
    {
        public TMP_Text objectiveText;
        public TMP_Text noticeText;
        public AudioSource completionSound;
        public string rocketSceneName = "RocketLaunchScene";

        readonly bool[] completed = new bool[3];
        readonly string[] names = { "Asosiy reaktorni yoqing", "Yoqilg‘i klapanlarini raketa bazasiga ulang", "Kosmodrom bilan aloqani tekshiring" };
        float noticeUntil;

        public bool AllComplete => completed[0] && completed[1] && completed[2];

        void Awake()
        {
            for (int i = 0; i < completed.Length; i++) completed[i] = PlayerPrefs.GetInt("OF_Terminal_" + i, 0) == 1;
        }

        void Start() { Refresh(); }

        void Update()
        {
            if (noticeText != null && Time.time > noticeUntil) noticeText.text = "";
        }

        public bool IsComplete(int index) => index >= 0 && index < completed.Length && completed[index];

        public void Complete(int index)
        {
            if (index < 0 || index >= completed.Length || completed[index]) return;
            completed[index] = true;
            PlayerPrefs.SetInt("OF_Terminal_" + index, 1);
            PlayerPrefs.Save();
            if (completionSound != null) completionSound.Play();
            ShowNotice(names[index] + " — bajarildi");
            Refresh();
        }

        public void TryLaunch()
        {
            if (!AllComplete)
            {
                ShowNotice("Startga ruxsat yo‘q. Avval uchta vazifani bajaring.");
                return;
            }
            ShowNotice("Startga ruxsat berildi!");
            SceneManager.LoadScene(rocketSceneName);
        }

        public void ShowNotice(string text)
        {
            if (noticeText == null) return;
            noticeText.text = text;
            noticeUntil = Time.time + 4f;
        }

        void Refresh()
        {
            if (objectiveText == null) return;
            objectiveText.text = "STANSIYA VAZIFALARI\n";
            for (int i = 0; i < names.Length; i++)
                objectiveText.text += (completed[i] ? "[✓] " : "[ ] ") + (i + 1) + ". " + names[i] + "\n";
            objectiveText.text += AllComplete ? "\nBarcha tizimlar shay! Boshqaruv pultida [F] ni bosing" : "\nTerminallarga qarab [E] ni bosing";
        }
    }
}
