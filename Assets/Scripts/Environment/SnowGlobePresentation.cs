using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SnowGlobe
{
    /// <summary>
    /// Applies presentation defaults for the snow globe: fog, ambient light, and camera post-processing.
    /// </summary>
    public class SnowGlobePresentation : MonoBehaviour
    {
        [SerializeField] Color fogColor = new Color(0.62f, 0.72f, 0.82f, 1f);
        [SerializeField] float fogDensity = 0.018f;
        [SerializeField] Color ambientSky = new Color(0.48f, 0.56f, 0.68f);
        [SerializeField] Color ambientEquator = new Color(0.34f, 0.36f, 0.40f);
        [SerializeField] Color ambientGround = new Color(0.12f, 0.11f, 0.10f);

        void Awake()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambientSky;
            RenderSettings.ambientEquatorColor = ambientEquator;
            RenderSettings.ambientGroundColor = ambientGround;
            RenderSettings.reflectionIntensity = 0.54f;

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.025f, 0.03f, 0.045f, 1f);
                cam.allowHDR = true;
                var extra = cam.GetUniversalAdditionalCameraData();
                extra.renderPostProcessing = true;
                extra.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            }
        }
    }
}
