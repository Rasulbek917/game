using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CustomGame
{
    public sealed class CityMissionFlow : MonoBehaviour
    {
        public Transform player;
        public Transform[] destinations;
        public Renderer[] statusLamps;
        public GameObject stationGate;
        public GameObject rocketCamera;
        public OrbitalFrontier.RocketController rocket;
        public TMP_Text objectiveText;
        public TMP_Text markerText;
        public TMP_Text interactionText;
        public TMP_Text resultText;
        public AudioSource completionSound;
        public int currentMission;

        static readonly string[] Titles = {
            "1-VAZIFA: Kosmodrom darvozasiga boring.",
            "2-VAZIFA: Asosiy reaktorni ishga tushiring.",
            "3-VAZIFA: Bort kompyuterini tekshiring.",
            "4-VAZIFA: Falcon 9 raketasiga yoqilg‘i quying.",
            "5-VAZIFA: Raketaga chiqib kosmosga uching."
        };
        static readonly string[] Instructions = {
            "Ko‘k belgi bo‘ylab darvozaga boring va [E] tugmasini bosing.",
            "Stansiyaga kiring, reaktor pultida [E] tugmasini bosing.",
            "Bort kompyuteriga boring va [E] bilan diagnostika qiling.",
            "Yoqilg‘i pultida [E] ni bosing va quyish tugashini kuting.",
            "Raketa yoniga boring va [F] bilan unga o‘ting. So‘ng [SPACE] ni bosing."
        };
        static readonly string[] Names = { "Kosmodrom darvozasi", "Reaktor pulti", "Bort kompyuteri", "Yoqilg‘i pulti", "Falcon 9" };
        Camera view;
        bool busy;
        bool boarded;
        float noticeUntil;

        void Start()
        {
            if (player == null || destinations == null || destinations.Length != 5) { enabled = false; return; }
            view = Camera.main;
            if (rocket != null) rocket.enabled = false;
            if (rocketCamera != null) rocketCamera.SetActive(false);
            ShowMission();
        }

        void Update()
        {
            if (boarded || player == null || currentMission >= 5) return;
            if (view == null || !view.isActiveAndEnabled) view = Camera.main;
            Transform target = destinations[currentMission];
            if (target == null) return;
            float distance = Vector3.Distance(player.position, target.position);
            if (markerText != null && view != null)
            {
                Vector3 screen = view.WorldToScreenPoint(target.position + Vector3.up * 2.5f);
                markerText.gameObject.SetActive(screen.z > 0);
                if (screen.z > 0)
                {
                    markerText.rectTransform.position = new Vector3(
                        Mathf.Clamp(screen.x, 90, Screen.width - 90),
                        Mathf.Clamp(screen.y, 65, Screen.height - 65), 0);
                    markerText.text = "◆ " + distance.ToString("N0") + " m — " + Names[currentMission];
                }
            }
            bool near = distance < (currentMission == 4 ? 6f : 3.5f);
            if (interactionText != null) interactionText.text = busy || !near ? "" :
                currentMission == 4 ? "[F] — Raketaga chiqish" : "[E] — Ishga tushirish";
            if (!busy && near && currentMission == 4 && Input.GetKeyDown(KeyCode.F)) BoardRocket();
            else if (!busy && near && Input.GetKeyDown(KeyCode.E)) StartCoroutine(Complete());
            if (resultText != null && Time.time > noticeUntil && !busy) resultText.text = "";
        }

        IEnumerator Complete()
        {
            busy = true;
            if (currentMission == 3)
            {
                for (int percent = 0; percent <= 100; percent += 5)
                {
                    if (resultText != null) resultText.text = "Yoqilg‘i quyilmoqda: " + percent + "%";
                    yield return new WaitForSeconds(.25f);
                }
            }
            if (currentMission == 0 && stationGate != null) stationGate.SetActive(false);
            if (statusLamps != null && currentMission < statusLamps.Length && statusLamps[currentMission] != null)
                statusLamps[currentMission].material.color = new Color(.1f, 1f, .3f);
            if (completionSound != null) completionSound.Play();
            string result = currentMission == 2 ? "Diagnostika yakunlandi: Barcha tizimlar soz" :
                currentMission == 3 ? "Falcon 9 yoqilg‘isi to‘ldi. Parvozga ruxsat berildi!" : "Vazifa bajarildi";
            currentMission++;
            if (resultText != null) { resultText.text = result; noticeUntil = Time.time + 5f; }
            ShowMission();
            busy = false;
        }

        void BoardRocket()
        {
            boarded = true;
            currentMission = 5;
            if (interactionText != null) interactionText.text = "";
            if (markerText != null) markerText.gameObject.SetActive(false);
            if (objectiveText != null) objectiveText.text = "Bajarildi: 5 / 5\n[SPACE] — Raketani uchirish";
            if (player != null) player.gameObject.SetActive(false);
            if (rocketCamera != null) rocketCamera.SetActive(true);
            if (rocket != null) { rocket.requireStartKey = true; rocket.enabled = true; }
        }

        void ShowMission()
        {
            if (objectiveText != null && currentMission < 5)
                objectiveText.text = Titles[currentMission] + "\n" + Instructions[currentMission] +
                    "\nBajarildi: " + currentMission + " / 5";
        }
    }
}
