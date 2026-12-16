using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.AudioSpectrum
{
    public class BarsAudioSpectrum : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Sprite barsSprite;
        [SerializeField] private RectTransform barsParent;
        [Header("Settings")]
        [SerializeField] private Color barsColor = Color.white;
        [SerializeField] private int barsCount = 10;
        [Header("Tweaking")]
        [SerializeField] private float maxBarHeight = 50f;
        [SerializeField] private float amplitudePower = 10f;
        [SerializeField] private int amplitudeMultiplier = 1000000;
        [SerializeField] [Range(0, 1)] private float amplitudeSensitivityMultiplier = 1;
        [SerializeField] private float smoothSpeed = 5f;

        [Tooltip("Refresh rate : if <= 0 -> every frame\n if refreshrate = 60 -> 60 times per seconds")]
        [SerializeField] private float refreshRate = 20;

        private List<RectTransform> bars = new List<RectTransform>();
        private float[] targetHeights = null;
        private Vector2[] rectBars = null;
        private Coroutine coroutine;

        private void OnEnable()
        {
            coroutine = StartCoroutine(UpdateCoroutine());
        }

        private void OnDisable()
        {
            StopCoroutine(coroutine);
        }

        private IEnumerator UpdateCoroutine()
        {
            while (enabled)
            {
                if (bars.Count != barsCount)
                    UpdateBarsCount();
                
                UpdateSpectrumTargets();
                UpdateSpectrumBarSizes();
                if (refreshRate > 0)
                    yield return new WaitForSeconds(1 / refreshRate);
                else
                    yield return new WaitForEndOfFrame();
            }
        }

        private void UpdateSpectrumBarSizes()
        {
            for (int i = 0; i < bars.Count; i++)
            {
                rectBars[i].y = Mathf.Lerp(rectBars[i].y, targetHeights[i], 1 / refreshRate * smoothSpeed);
                bars[i].sizeDelta = rectBars[i];
            }
        }

        private void UpdateSpectrumTargets()
        {
            float[] spectrumData = new float[barsCount];
            audioSource.GetSpectrumData(spectrumData, 0, FFTWindow.Blackman);

            if (targetHeights == null || targetHeights.Length != barsCount)
                targetHeights = new float[barsCount];
            if (rectBars == null || rectBars.Length != barsCount)
                rectBars = new Vector2[barsCount];

            for (int i = 0; i < barsCount; i++)
            {
                targetHeights[i] = Mathf.Clamp(Mathf.Pow(spectrumData[i] * amplitudeMultiplier * amplitudeSensitivityMultiplier, amplitudePower), 0, maxBarHeight);
                rectBars[i] = bars[i].sizeDelta;
            }
        }

        public void UpdateBarsCount()
        {
            if (barsCount == bars.Count)
                return;
            ClearBars();
            CreateNewBars();

            LayoutRebuilder.ForceRebuildLayoutImmediate(barsParent);
        }

        private void ClearBars()
        {
            foreach (Transform bar in barsParent)
            {
                if (!Application.isPlaying)
                    DestroyImmediate(bar.gameObject);
                else
                    Destroy(bar.gameObject);
            }

            bars.Clear();
        }

        private void CreateNewBars()
        {
            for (int i = 0; i < barsCount; i++)
            {
                GameObject barGO = new GameObject(
                    string.Format("Bar {0}", i),
                    typeof(RectTransform), typeof(Image)
                );

                barGO.transform.SetParent(barsParent.transform, false);

                Image image = barGO.GetComponent<Image>();
                image.sprite = barsSprite;
                image.color = barsColor;

                RectTransform rectTransform = barGO.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, 0);
                bars.Add(rectTransform);
            }
        }

#if UNITY_EDITOR
        internal void PreviewBars()
        {
            if (bars.Count != barsCount)
                UpdateBarsCount();

            for (int i = 0; i < bars.Count; i++)
            {
                float height = UnityEngine.Random.Range(0, maxBarHeight);
                bars[i].sizeDelta = new Vector2(bars[i].sizeDelta.x, height);
            }
        }


#endif
    }
}