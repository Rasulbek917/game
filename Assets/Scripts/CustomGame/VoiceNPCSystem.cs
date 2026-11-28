using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace CustomGame
{
    public sealed class VoiceNPCSystem : MonoBehaviour
    {
        [Serializable] sealed class ApiConfig
        {
            public string openAiApiKey, chatModel, transcriptionModel, speechModel, speechVoice;
        }
        [Serializable] sealed class Message { public string role, content; public Message(string r, string c) { role = r; content = c; } }
        [Serializable] sealed class ChatRequest { public string model; public Message[] messages; public int max_tokens = 120; }
        [Serializable] sealed class ChatChoice { public Message message; }
        [Serializable] sealed class ChatResponse { public ChatChoice[] choices; }
        [Serializable] sealed class Transcript { public string text; }
        [Serializable] sealed class SpeechRequest { public string model, input, voice, response_format = "wav"; }

        public Transform player;
        public Camera playerCamera;
        public TMP_Text subtitle;
        public TMP_Text prompt;
        public float talkDistance = 4f;
        public float maxRecordingSeconds = 8f;
        ApiConfig config;
        VoiceNPC nearby;
        AudioClip recording;
        AudioSource speaker;
        bool processing;
        float subtitleUntil;

        void Awake()
        {
            TextAsset asset = Resources.Load<TextAsset>("ApiConfig");
            if (asset != null) config = JsonUtility.FromJson<ApiConfig>(asset.text);
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.spatialBlend = 0;
        }

        void Update()
        {
            if (player == null || playerCamera == null) return;
            if (!processing && recording == null) FindNearby();
            if (prompt != null) prompt.text = nearby == null ? "" :
                recording != null ? "[V] — Gapni yakunlash" : "[V] — " + nearby.displayName + " bilan gaplashish";
            if (Input.GetKeyDown(KeyCode.V))
            {
                if (recording != null) StopRecording();
                else if (!processing && nearby != null) StartRecording();
            }
            if (recording != null && !Microphone.IsRecording(null)) StopRecording();
            if (subtitle != null && Time.time > subtitleUntil && !processing) subtitle.text = "";
        }

        void FindNearby()
        {
            nearby = null;
            float best = talkDistance * talkDistance;
            foreach (VoiceNPC npc in FindObjectsOfType<VoiceNPC>())
            {
                float distance = (npc.transform.position - player.position).sqrMagnitude;
                if (distance >= best) continue;
                Vector3 direction = (npc.transform.position - playerCamera.transform.position).normalized;
                if (Vector3.Dot(playerCamera.transform.forward, direction) < .15f) continue;
                nearby = npc;
                best = distance;
            }
        }

        void StartRecording()
        {
            if (Microphone.devices.Length == 0) { Say("Mikrofon topilmadi."); return; }
            recording = Microphone.Start(null, false, Mathf.CeilToInt(maxRecordingSeconds), 16000);
            if (recording == null) { Say("Mikrofon ishga tushmadi."); return; }
            Say("Gapiring. Tugatish uchun [V] ni bosing.");
        }

        void StopRecording()
        {
            if (recording == null) return;
            int samples = Microphone.IsRecording(null) ? Mathf.Max(0, Microphone.GetPosition(null)) : recording.samples;
            Microphone.End(null);
            AudioClip clip = recording;
            recording = null;
            if (samples < 1600) { Say("Ovoz juda qisqa yozildi."); return; }
            float[] data = new float[samples * clip.channels];
            clip.GetData(data, 0);
            StartCoroutine(Answer(Wav(data, clip.frequency, clip.channels), nearby));
        }

        IEnumerator Answer(byte[] wav, VoiceNPC npc)
        {
            processing = true;
            if (config == null || string.IsNullOrWhiteSpace(config.openAiApiKey))
            {
                Say("Jonli suhbat uchun ApiConfig.json fayliga OpenAI kalitini kiriting.");
                processing = false;
                yield break;
            }
            Say("Ovoz tanilmoqda...");
            var form = new List<IMultipartFormSection> {
                new MultipartFormFileSection("file", wav, "savol.wav", "audio/wav"),
                new MultipartFormDataSection("model", config.transcriptionModel),
                new MultipartFormDataSection("language", "uz")
            };
            string spoken;
            using (var request = UnityWebRequest.Post("https://api.openai.com/v1/audio/transcriptions", form))
            {
                request.SetRequestHeader("Authorization", "Bearer " + config.openAiApiKey);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) { Fail("Ovozni tanish", request); yield break; }
                spoken = JsonUtility.FromJson<Transcript>(request.downloadHandler.text)?.text;
            }
            if (string.IsNullOrWhiteSpace(spoken)) { Say("Ovoz tushunilmadi."); processing = false; yield break; }
            Say("Siz: " + spoken);
            var chat = new ChatRequest {
                model = config.chatModel,
                messages = new[] {
                    new Message("system", "Siz kosmodromdagi " + npc.role + "siz. Ismingiz " + npc.displayName + ". Faqat tabiiy o‘zbek tilida, qisqa va syujetga mos javob bering. Shaxsiy ma’lumot so‘ramang."),
                    new Message("user", spoken)
                }
            };
            string reply;
            using (var request = JsonPost("https://api.openai.com/v1/chat/completions", JsonUtility.ToJson(chat)))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) { Fail("Suhbat", request); yield break; }
                ChatResponse answer = JsonUtility.FromJson<ChatResponse>(request.downloadHandler.text);
                reply = answer?.choices != null && answer.choices.Length > 0 ? answer.choices[0].message?.content : null;
            }
            if (string.IsNullOrWhiteSpace(reply)) { Say("Javob olinmadi."); processing = false; yield break; }
            Say(npc.displayName + ": " + reply, 15f);
            var speech = new SpeechRequest { model = config.speechModel, input = reply, voice = config.speechVoice };
            using (var request = JsonPost("https://api.openai.com/v1/audio/speech", JsonUtility.ToJson(speech)))
            {
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    AudioClip clip = DecodePcmWav(request.downloadHandler.data);
                    if (clip != null) { speaker.clip = clip; speaker.Play(); }
                }
            }
            processing = false;
        }

        UnityWebRequest JsonPost(string url, string json)
        {
            var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + config.openAiApiKey);
            return request;
        }

        void Fail(string stage, UnityWebRequest request)
        {
            Say(stage + " xatosi: " + request.responseCode + ". Ulanish va kalitni tekshiring.");
            processing = false;
        }

        void Say(string value, float seconds = 6f)
        {
            if (subtitle != null) subtitle.text = value;
            subtitleUntil = Time.time + seconds;
        }

        static byte[] Wav(float[] samples, int frequency, int channels)
        {
            byte[] bytes = new byte[44 + samples.Length * 2];
            using (var stream = new System.IO.MemoryStream(bytes))
            using (var writer = new System.IO.BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(bytes.Length - 8);
                writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1);
                writer.Write((short)channels); writer.Write(frequency); writer.Write(frequency * channels * 2);
                writer.Write((short)(channels * 2)); writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(samples.Length * 2);
                foreach (float sample in samples) writer.Write((short)(Mathf.Clamp(sample, -1, 1) * 32767));
            }
            return bytes;
        }

        static AudioClip DecodePcmWav(byte[] data)
        {
            if (data == null || data.Length < 44 || Encoding.ASCII.GetString(data, 0, 4) != "RIFF") return null;
            int channels = BitConverter.ToInt16(data, 22);
            int frequency = BitConverter.ToInt32(data, 24);
            int bits = BitConverter.ToInt16(data, 34);
            int offset = 12;
            while (offset + 8 <= data.Length && Encoding.ASCII.GetString(data, offset, 4) != "data")
                offset += 8 + BitConverter.ToInt32(data, offset + 4);
            if (offset + 8 > data.Length || bits != 16 || channels < 1 || frequency < 8000) return null;
            int length = Mathf.Min(BitConverter.ToInt32(data, offset + 4), data.Length - offset - 8) / 2;
            if (length <= 0) return null;
            float[] samples = new float[length];
            for (int i = 0; i < length; i++) samples[i] = BitConverter.ToInt16(data, offset + 8 + i * 2) / 32768f;
            AudioClip clip = AudioClip.Create("O‘zbekcha javob", length / channels, channels, frequency, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }

}
