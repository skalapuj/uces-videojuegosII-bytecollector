using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ByteCollector.EditorTools
{
    public static class RetroAudioGenerator
    {
        [MenuItem("ByteCollector/Audio/Generar Efectos y Música (.wav)")]
        public static void GenerateAllAudioAssets()
        {
            string folderPath = "Assets/Audio";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // 1. SFX Recolección de Bit (arpegio agudo rápido tipo moneda/dato)
            SaveWav(Path.Combine(folderPath, "SFX_BitCollected.wav"), GenerateSweep(660f, 1320f, 0.12f, 0.4f, true));

            // 2. SFX Daño / Glitch (descenso grave con ruido tipo error de sistema)
            SaveWav(Path.Combine(folderPath, "SFX_PlayerDamage.wav"), GenerateDamageNoise(0.28f, 0.5f));

            // 3. SFX Memory Flush (barrido ascendente futurista de limpieza de buffer)
            SaveWav(Path.Combine(folderPath, "SFX_MemoryFlush.wav"), GenerateSweep(220f, 1760f, 0.55f, 0.45f, false));

            // 4. Música de Fondo (bucle sintetizado minimalista cyberpunk de 4 segundos)
            SaveWav(Path.Combine(folderPath, "BGM_ByteCollectorLoop.wav"), GenerateAmbientLoop(4.0f, 0.25f));

            AssetDatabase.Refresh();
            Debug.Log("[RetroAudioGenerator] ¡Los 4 archivos .wav fueron generados exitosamente en Assets/Audio!");
        }

        private static float[] GenerateSweep(float startFreq, float endFreq, float duration, float volume, bool squareWave)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += (2f * Mathf.PI * freq) / sampleRate;

                float wave = squareWave ? Mathf.Sign(Mathf.Sin(phase)) : Mathf.Sin(phase);
                float envelope = 1f - t; // Fade out suave al final
                data[i] = wave * volume * envelope;
            }

            return data;
        }

        private static float[] GenerateDamageNoise(float duration, float volume)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[samples];
            System.Random rng = new System.Random(42);
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(180f, 55f, t);
                phase += (2f * Mathf.PI * freq) / sampleRate;

                float saw = Mathf.Sign(Mathf.Sin(phase));
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.35f;
                float envelope = 1f - t;
                data[i] = (saw * 0.65f + noise) * volume * envelope;
            }

            return data;
        }

        private static float[] GenerateAmbientLoop(float duration, float volume)
        {
            int sampleRate = 44100;
            int samples = Mathf.CeilToInt(sampleRate * duration);
            float[] data = new float[samples];
            float[] notes = { 110f, 130.81f, 146.83f, 164.81f, 130.81f, 110f, 98f, 110f }; // A2, C3, D3, E3...
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                int noteIndex = Mathf.FloorToInt(t * notes.Length) % notes.Length;
                float freq = notes[noteIndex];
                phase += (2f * Mathf.PI * freq) / sampleRate;

                float wave = Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2f) * 0.3f;
                data[i] = wave * volume;
            }

            return data;
        }

        private static void SaveWav(string filePath, float[] samples)
        {
            int sampleRate = 44100;
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                int byteCount = samples.Length * 2;
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + byteCount);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                writer.Write(16);
                writer.Write((short)1); // PCM
                writer.Write((short)1); // Mono
                writer.Write(sampleRate);
                writer.Write(sampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(byteCount);

                foreach (float sample in samples)
                {
                    short pcm = (short)(Mathf.Clamp(sample, -1f, 1f) * short.MaxValue);
                    writer.Write(pcm);
                }
            }
        }
    }
}